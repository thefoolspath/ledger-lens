using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Aspire.Hosting.Testing;
using LedgerLens.ErrorCatalog.Database;
using LedgerLens.ErrorCatalog.Migrations;
using Microsoft.EntityFrameworkCore;

namespace LedgerLens.DistributedAppTests;

public sealed class ErrorCatalogDistributedTests
{
    [Fact]
    public async Task Published_error_message_refreshes_in_a_backend_service_through_Gateway()
    {
        if (!string.Equals(Environment.GetEnvironmentVariable("LEDGERLENS_RUN_DISTRIBUTED_TESTS"), "1", StringComparison.Ordinal))
            return;

        using var timeout = new CancellationTokenSource(TimeSpan.FromMinutes(4));
        var arguments = new[]
        {
            "--LedgerLens:Runtime:UsePersistentVolumes=false",
            "--Parameters:fixed-user-id=0198f0aa-0000-7000-8000-000000000001",
            "--Parameters:fixed-user-email=owner@example.invalid",
        };
        var builder = await DistributedApplicationTestingBuilder.CreateAsync<Projects.LedgerLens_AppHost>(
            arguments, timeout.Token);
        await using var application = await builder.BuildAsync(timeout.Token);
        await application.StartAsync(timeout.Token);
        await application.ResourceNotifications.WaitForResourceHealthyAsync("error-catalog-api", timeout.Token);
        await application.ResourceNotifications.WaitForResourceHealthyAsync("web", timeout.Token);
        using var client = application.CreateHttpClient("web");

        const string code = "common.resource.not_found";
        using var catalogResponse = await client.PostAsJsonAsync("/api/error-catalog/v1/error-messages/get-one",
            new { code, values = Array.Empty<string>() }, timeout.Token);
        Assert.Equal(HttpStatusCode.OK, catalogResponse.StatusCode);
        using var catalogBody = JsonDocument.Parse(await catalogResponse.Content.ReadAsStringAsync(timeout.Token));
        Assert.Equal("Resource not found", catalogBody.RootElement.GetProperty("data").GetProperty("title").GetString());

        var connectionString = await application.GetConnectionStringAsync("error-catalog-db", timeout.Token);
        Assert.False(string.IsNullOrWhiteSpace(connectionString));
        var options = new DbContextOptionsBuilder<ErrorCatalogDbContext>().UseNpgsql(connectionString).Options;
        await using var db = new ErrorCatalogDbContext(options);
        var publisher = new ErrorMessagePublisher(db);
        var edit = new ErrorMessagePublishRequest(code, "en-US", "Published synthetic missing",
            "The synthetic resource was not found.", 1, "synthetic-reviewer");
        var preview = await publisher.PreviewAsync(edit, timeout.Token);
        Assert.Equal("Resource not found", preview.CurrentTitle);
        Assert.Equal(2, await publisher.PublishAsync(edit, timeout.Token));

        var updated = false;
        string? lastTitle = null;
        for (var attempt = 0; attempt < 45 && !updated; attempt++)
        {
            using var response = await client.GetAsync(
                $"/api/portfolio/v1/portfolios/get-one/{Guid.CreateVersion7()}", timeout.Token);
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            using var problem = JsonDocument.Parse(await response.Content.ReadAsStringAsync(timeout.Token));
            Assert.Equal(code, problem.RootElement.GetProperty("code").GetString());
            lastTitle = problem.RootElement.GetProperty("title").GetString();
            updated = lastTitle == "Published synthetic missing";
            if (!updated)
                await Task.Delay(TimeSpan.FromSeconds(2), timeout.Token);
        }
        Assert.True(updated, $"Published snapshot was not observed; last title: {lastTitle}");
    }
}

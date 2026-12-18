using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Aspire.Hosting.Testing;
using LedgerLens.IdentityAccessDemo.Database;
using LedgerLens.IdentityAccessDemo.Migrations;
using Microsoft.EntityFrameworkCore;

namespace LedgerLens.DistributedAppTests;

public sealed class IdentityAccessDemoDistributedTests
{
    [Fact]
    public async Task IdentityAccessDemo_migration_and_two_operations_work_through_web_and_Gateway_against_ephemeral_PostgreSQL()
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
        await application.ResourceNotifications.WaitForResourceHealthyAsync("web", timeout.Token);
        using var client = application.CreateHttpClient("web");

        var requestId = Guid.CreateVersion7();
        var request = new { requestId, email = "synthetic@example.test", displayName = "Synthetic User" };
        using var created = await client.PostAsJsonAsync("/api/identity-demo/v1/users/create", request, timeout.Token);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.NotNull(created.Headers.Location);
        using var createdBody = JsonDocument.Parse(await created.Content.ReadAsStringAsync(timeout.Token));
        var userId = createdBody.RootElement.GetProperty("data").GetProperty("id").GetGuid();
        Assert.Equal($"/api/identity-demo/v1/users/get-one/{userId}", created.Headers.Location.OriginalString);
        Assert.Equal(7, userId.Version);

        using var retry = await client.PostAsJsonAsync("/api/identity-demo/v1/users/create", request, timeout.Token);
        Assert.Equal(HttpStatusCode.Created, retry.StatusCode);
        using var retryBody = JsonDocument.Parse(await retry.Content.ReadAsStringAsync(timeout.Token));
        Assert.Equal(userId, retryBody.RootElement.GetProperty("data").GetProperty("id").GetGuid());

        using var getOne = await client.GetAsync($"/api/identity-demo/v1/users/get-one/{userId}", timeout.Token);
        Assert.Equal(HttpStatusCode.OK, getOne.StatusCode);
        using var getOneBody = JsonDocument.Parse(await getOne.Content.ReadAsStringAsync(timeout.Token));
        Assert.Equal(userId, getOneBody.RootElement.GetProperty("data").GetProperty("id").GetGuid());

        using var emailConflict = await client.PostAsJsonAsync("/api/identity-demo/v1/users/create",
            new { requestId = Guid.CreateVersion7(), email = "SYNTHETIC@example.test", displayName = "Other User" },
            timeout.Token);
        Assert.Equal(HttpStatusCode.Conflict, emailConflict.StatusCode);
        using var emailConflictBody = JsonDocument.Parse(await emailConflict.Content.ReadAsStringAsync(timeout.Token));
        Assert.Equal("identity_demo.users.Error.email_already_exists", emailConflictBody.RootElement.GetProperty("code").GetString());
        Assert.Equal("Email already exists", emailConflictBody.RootElement.GetProperty("title").GetString());

        using var requestConflict = await client.PostAsJsonAsync("/api/identity-demo/v1/users/create",
            new { requestId, email = "other@example.test", displayName = "Other User" }, timeout.Token);
        Assert.Equal(HttpStatusCode.Conflict, requestConflict.StatusCode);
        using var requestConflictBody = JsonDocument.Parse(await requestConflict.Content.ReadAsStringAsync(timeout.Token));
        Assert.Equal("identity_demo.users.Error.request_id_conflict", requestConflictBody.RootElement.GetProperty("code").GetString());

        using var resolved = await client.PostAsJsonAsync("/api/identity-demo/v1/error-messages/get-one",
            new { code = "identity_demo.users.Error.request_id_conflict", values = Array.Empty<string>() }, timeout.Token);
        Assert.Equal(HttpStatusCode.OK, resolved.StatusCode);
        using var resolvedBody = JsonDocument.Parse(await resolved.Content.ReadAsStringAsync(timeout.Token));
        Assert.Equal("Request ID conflict", resolvedBody.RootElement.GetProperty("data").GetProperty("title").GetString());

        var connectionString = await application.GetConnectionStringAsync("identity-demo-db", timeout.Token);
        Assert.False(string.IsNullOrWhiteSpace(connectionString));
        var options = new DbContextOptionsBuilder<IdentityAccessDemoDbContext>()
            .UseNpgsql(connectionString).Options;
        await using var db = new IdentityAccessDemoDbContext(options);
        var publisher = new ErrorMessagePublisher(db);
        var edit = new ErrorMessagePublishRequest(
            "identity_demo.users.Error.request_id_conflict", "en-US", "Reviewed request conflict",
            "This synthetic request ID was already used.", 1, "synthetic-reviewer");
        var preview = await publisher.PreviewAsync(edit, timeout.Token);
        Assert.Equal(1, preview.CurrentVersion);
        Assert.Equal("Request ID conflict", preview.CurrentTitle);
        Assert.Empty(await db.ErrorMessageRevisions.AsNoTracking().ToListAsync(timeout.Token));
        var newVersion = await publisher.PublishAsync(edit, timeout.Token);
        Assert.Equal(2, newVersion);
        Assert.Single(await db.ErrorMessageRevisions.AsNoTracking().Where(x =>
            x.Code == "identity_demo.users.Error.request_id_conflict" && x.Culture == "en-US").ToListAsync(timeout.Token));
        await Assert.ThrowsAsync<InvalidOperationException>(() => publisher.PublishAsync(
            new ErrorMessagePublishRequest("identity_demo.users.Error.request_id_conflict", "en-US",
                "Stale edit", "This stale edit must not publish.", 1, "synthetic-reviewer"), timeout.Token));

        using var published = await client.PostAsJsonAsync("/api/identity-demo/v1/error-messages/get-one",
            new { code = "identity_demo.users.Error.request_id_conflict", values = Array.Empty<string>() }, timeout.Token);
        Assert.Equal(HttpStatusCode.OK, published.StatusCode);
        using var publishedBody = JsonDocument.Parse(await published.Content.ReadAsStringAsync(timeout.Token));
        Assert.Equal("Reviewed request conflict",
            publishedBody.RootElement.GetProperty("data").GetProperty("title").GetString());
    }
}

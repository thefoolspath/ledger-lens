using System.Net.Http.Json;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace LedgerLens.ServiceDefaults;

public sealed class ErrorMessageSnapshotRefreshService(
    IHttpClientFactory clientFactory,
    PublishedErrorMessageCache cache,
    ILogger<ErrorMessageSnapshotRefreshService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await RefreshAsync(stoppingToken);
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(30));
        while (await timer.WaitForNextTickAsync(stoppingToken))
            await RefreshAsync(stoppingToken);
    }

    private async Task RefreshAsync(CancellationToken cancellationToken)
    {
        try
        {
            using var client = clientFactory.CreateClient("error-catalog-snapshot");
            using var response = await client.GetAsync("/internal/v1/error-messages/get-list", cancellationToken);
            response.EnsureSuccessStatusCode();
            var snapshot = await response.Content.ReadFromJsonAsync<CatalogSnapshotResponse>(
                cancellationToken: cancellationToken);
            if (snapshot?.Data is null)
                throw new InvalidOperationException("The error catalog returned no snapshot.");
            if (snapshot.Meta?.Version != cache.Version)
                cache.Replace(snapshot.Data, snapshot.Meta?.Version ?? 0);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            logger.LogWarning("Error catalog snapshot refresh failed: {FailureType}", exception.GetType().Name);
        }
    }

    private sealed record CatalogSnapshotResponse(PublishedErrorMessage[] Data, CatalogSnapshotMeta? Meta);
    private sealed record CatalogSnapshotMeta(long Version);
}

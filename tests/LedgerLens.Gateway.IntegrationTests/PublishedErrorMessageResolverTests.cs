using System.Globalization;
using LedgerLens.ServiceDefaults;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging.Abstractions;

namespace LedgerLens.Gateway.IntegrationTests;

public sealed class PublishedErrorMessageResolverTests
{
    [Fact]
    public void Published_snapshot_replaces_legacy_text_and_refreshes_without_restart()
    {
        var cache = new PublishedErrorMessageCache();
        var registrations = new ServiceCollection();
        registrations.AddLogging();
        registrations.AddLocalization();
        using var services = registrations.BuildServiceProvider();
        var resolver = new PublishedErrorMessageResolver(cache,
            services.GetRequiredService<IStringLocalizer<SharedApiMessages>>(),
            NullLogger<PublishedErrorMessageResolver>.Instance);
        var previous = CultureInfo.CurrentUICulture;
        try
        {
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("th-TH");
            cache.Replace([
                new("common.validation.invalid_request", "en-US", "English", "Email {0}", 1),
                new("common.validation.invalid_request", "th-TH", "ไทย", "อีเมล {0}", 1),
            ]);
            Assert.Equal("ไทย", resolver.Resolve("common.validation.invalid_request", "Title"));
            Assert.Equal("อีเมล synthetic@example.test", resolver.Resolve(
                "common.validation.invalid_request", "Detail", ["synthetic@example.test"]));

            cache.Replace([new("common.validation.invalid_request", "en-US", "Published version 2", "Updated", 2)]);
            Assert.Equal("Published version 2", resolver.Resolve("common.validation.invalid_request", "Title"));
            Assert.Equal("Message not found in DB.", resolver.Resolve("missing.Error.code", "Title"));
        }
        finally
        {
            CultureInfo.CurrentUICulture = previous;
        }
    }
}

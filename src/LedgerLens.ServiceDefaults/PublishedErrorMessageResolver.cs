using System.Globalization;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;

namespace LedgerLens.ServiceDefaults;

public sealed class PublishedErrorMessageResolver(
    PublishedErrorMessageCache cache,
    IStringLocalizer<SharedApiMessages> legacyMessages,
    ILogger<PublishedErrorMessageResolver> logger) : IErrorMessageResolver
{
    public string Resolve(string code, string member, IReadOnlyList<string>? values = null)
    {
        var culture = CultureInfo.CurrentUICulture.Name == "th-TH" ? "th-TH" : "en-US";
        if (cache.TryGet(code, culture, out var message) ||
            (culture != "en-US" && cache.TryGet(code, "en-US", out message)))
        {
            try
            {
                var template = member == "Title" ? message!.Title : message!.Detail;
                return string.Format(CultureInfo.GetCultureInfo(message.Culture), template,
                    (values ?? []).Cast<object>().ToArray());
            }
            catch (FormatException)
            {
                logger.LogWarning("Published error template is invalid: {Code} {Culture}", code, message!.Culture);
                return "Message not found in DB.";
            }
        }

        // Existing RESX entries remain a migration fallback until every service has moved.
        var legacy = legacyMessages[$"{code}.{member}"];
        if (!legacy.ResourceNotFound)
            return legacy.Value;
        logger.LogWarning("Error message was not found: {Code} {Culture}", code, culture);
        return "Message not found in DB.";
    }
}

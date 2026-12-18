using LedgerLens.ErrorCatalog.Database;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace LedgerLens.ErrorCatalog.Api;

public sealed class ErrorMessageResolver(ErrorCatalogDbContext db, ILogger<ErrorMessageResolver> logger)
{
    public async Task<ResolvedErrorMessage> ResolveAsync(string code, string culture, string[] values, CancellationToken cancellationToken)
    {
        var selectedCulture = culture.StartsWith("th", StringComparison.OrdinalIgnoreCase) ? "th-TH" : "en-US";
        ErrorMessageRecord? template;
        try
        {
            template = await db.Messages.AsNoTracking().SingleOrDefaultAsync(
                x => x.Code == code && x.Culture == selectedCulture, cancellationToken);
            if (template is null && selectedCulture != "en-US")
                template = await db.Messages.AsNoTracking().SingleOrDefaultAsync(
                    x => x.Code == code && x.Culture == "en-US", cancellationToken);
        }
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
        {
            logger.LogWarning("Error catalog lookup failed: {FailureType}", exception.GetType().Name);
            return Fallback(code);
        }
        if (template is null)
            return Fallback(code);
        try
        {
            var formatCulture = CultureInfo.GetCultureInfo(template.Culture);
            return new(code, template.Culture,
                string.Format(formatCulture, template.Title, values.Cast<object>().ToArray()),
                string.Format(formatCulture, template.Detail, values.Cast<object>().ToArray()), template.Version);
        }
        catch (FormatException)
        {
            return Fallback(code);
        }
    }

    private static ResolvedErrorMessage Fallback(string code) =>
        new(code, "en-US", "Message not found in DB.", "Message not found in DB.", 0);
}

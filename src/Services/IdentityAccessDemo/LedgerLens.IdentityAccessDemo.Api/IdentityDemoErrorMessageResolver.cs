using System.Globalization;
using LedgerLens.IdentityAccessDemo.Infrastructure;
using LedgerLens.ServiceDefaults;

namespace LedgerLens.IdentityAccessDemo.Api;

public sealed class IdentityDemoErrorMessageResolver(
    IErrorMessageStore store, PublishedErrorMessageCache cache,
    IErrorMessageResolver sharedMessages, ILogger<IdentityDemoErrorMessageResolver> logger)
    : IIdentityDemoErrorMessageResolver
{
    private const string MissingEnglish = "Message not found in DB.";
    private const string MissingThai = "ไม่พบข้อความใน DB";

    public async Task<ResolvedErrorMessage> ResolveAsync(
        string code, IReadOnlyList<string> values, CancellationToken cancellationToken)
    {
        var requestedCulture = CultureInfo.CurrentUICulture.Name == "th-TH" ? "th-TH" : "en-US";
        ErrorMessageTemplate? message = null;
        try
        {
            message = await store.GetAsync(code, requestedCulture, cancellationToken);
            if (message is null && requestedCulture != "en-US")
                message = await store.GetAsync(code, "en-US", cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            logger.LogWarning("Error message lookup failed. Code={Code} Culture={Culture} FailureType={FailureType}",
                code, requestedCulture, exception.GetType().Name);
        }

        // Preserve locally published edits until their revisions are reconciled into ErrorCatalog.
        if (message is { Version: > 1 })
            return FormatLocal(message, code, values, requestedCulture);
        if (cache.TryGet(code, requestedCulture, out var published) ||
            (requestedCulture != "en-US" && cache.TryGet(code, "en-US", out published)))
            return new(code, published!.Culture,
                sharedMessages.Resolve(code, "Title", values), sharedMessages.Resolve(code, "Detail", values));
        if (message is not null)
            return FormatLocal(message, code, values, requestedCulture);

        logger.LogWarning("Error message code {Code} was not found for culture {Culture}", code, requestedCulture);
        var fallback = requestedCulture == "th-TH" ? MissingThai : MissingEnglish;
        return new(code, requestedCulture, fallback, fallback);
    }

    private ResolvedErrorMessage FormatLocal(ErrorMessageTemplate message, string code,
        IReadOnlyList<string> values, string requestedCulture)
    {
        try
        {
            var culture = CultureInfo.GetCultureInfo(message.Culture);
            var arguments = values.Cast<object>().ToArray();
            return new(code, message.Culture,
                string.Format(culture, message.Title, arguments),
                string.Format(culture, message.Detail, arguments));
        }
        catch (Exception exception) when (exception is FormatException or CultureNotFoundException)
        {
            logger.LogWarning("Error message formatting failed. Code={Code} Culture={Culture} FailureType={FailureType}",
                code, message.Culture, exception.GetType().Name);
            var fallback = requestedCulture == "th-TH" ? MissingThai : MissingEnglish;
            return new(code, requestedCulture, fallback, fallback);
        }
    }
}

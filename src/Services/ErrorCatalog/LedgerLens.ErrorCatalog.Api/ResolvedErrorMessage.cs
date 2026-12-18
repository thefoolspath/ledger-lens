namespace LedgerLens.ErrorCatalog.Api;

public sealed record ResolvedErrorMessage(string Code, string Culture, string Title, string Detail, long Version);

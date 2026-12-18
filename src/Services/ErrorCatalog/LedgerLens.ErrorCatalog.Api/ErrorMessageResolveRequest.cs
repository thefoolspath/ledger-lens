namespace LedgerLens.ErrorCatalog.Api;

public sealed record ErrorMessageResolveRequest(string? Code, string? Culture, string[]? Values);

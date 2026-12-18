namespace LedgerLens.IdentityAccessDemo.Api;

public sealed record ErrorMessageResolveRequest(string Code, string[]? Values);

namespace LedgerLens.IdentityAccessDemo.Infrastructure;

public sealed record ErrorMessageTemplate(string Code, string Culture, string Title, string Detail, long Version = 1);

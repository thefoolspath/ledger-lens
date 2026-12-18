namespace LedgerLens.ServiceDefaults;

public sealed record PublishedErrorMessage(
    string Code, string Culture, string Title, string Detail, long Version);

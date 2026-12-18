namespace LedgerLens.IdentityAccessDemo.Migrations;

public sealed record ErrorMessagePublishRequest(
    string Code, string Culture, string Title, string Detail, long ExpectedVersion, string Editor);

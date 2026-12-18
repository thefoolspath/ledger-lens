namespace LedgerLens.ErrorCatalog.Migrations;

public sealed record ErrorMessagePreview(
    string Code, string Culture, long Version, string CurrentTitle, string CurrentDetail,
    string ProposedTitle, string ProposedDetail, string Editor);

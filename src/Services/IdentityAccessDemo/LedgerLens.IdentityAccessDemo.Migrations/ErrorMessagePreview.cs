namespace LedgerLens.IdentityAccessDemo.Migrations;

public sealed record ErrorMessagePreview(
    string Code, string Culture, long CurrentVersion,
    string CurrentTitle, string CurrentDetail,
    string ProposedTitle, string ProposedDetail, string Editor);

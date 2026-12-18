namespace LedgerLens.IdentityAccessDemo.Database.Models;

public sealed class ErrorMessageRecord
{
    public required string Code { get; set; }
    public required string Culture { get; set; }
    public required string Title { get; set; }
    public required string Detail { get; set; }
    public long Version { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
}

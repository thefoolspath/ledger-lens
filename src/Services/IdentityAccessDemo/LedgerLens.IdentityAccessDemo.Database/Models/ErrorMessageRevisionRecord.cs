namespace LedgerLens.IdentityAccessDemo.Database.Models;

public sealed class ErrorMessageRevisionRecord
{
    public Guid Id { get; set; }
    public required string Code { get; set; }
    public required string Culture { get; set; }
    public required string Title { get; set; }
    public required string Detail { get; set; }
    public long Version { get; set; }
    public required string Editor { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
}

using LedgerLens.IdentityAccessDemo.Database;
using LedgerLens.IdentityAccessDemo.Database.Models;
using Microsoft.EntityFrameworkCore;

namespace LedgerLens.IdentityAccessDemo.Migrations;

public sealed class ErrorMessagePublisher(IdentityAccessDemoDbContext db)
{
    public async Task<ErrorMessagePreview> PreviewAsync(
        ErrorMessagePublishRequest request, CancellationToken cancellationToken)
    {
        await ValidateAsync(request, cancellationToken);
        var current = await db.ErrorMessages.AsNoTracking().SingleOrDefaultAsync(
            x => x.Code == request.Code && x.Culture == request.Culture, cancellationToken);
        if (current is null || current.Version != request.ExpectedVersion)
            throw new InvalidOperationException("Message version is stale or code/culture is not published.");
        return new(request.Code, request.Culture, current.Version,
            current.Title, current.Detail, request.Title, request.Detail, request.Editor);
    }

    public async Task<long> PublishAsync(ErrorMessagePublishRequest request, CancellationToken cancellationToken)
    {
        await ValidateAsync(request, cancellationToken);
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var updatedAt = DateTimeOffset.UtcNow;
        var newVersion = checked(request.ExpectedVersion + 1);
        var updated = await db.ErrorMessages
            .Where(x => x.Code == request.Code && x.Culture == request.Culture && x.Version == request.ExpectedVersion)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(x => x.Title, request.Title)
                .SetProperty(x => x.Detail, request.Detail)
                .SetProperty(x => x.Version, newVersion)
                .SetProperty(x => x.UpdatedAt, updatedAt), cancellationToken);
        if (updated != 1)
            throw new InvalidOperationException("Message version is stale or code/culture is not published.");

        db.ErrorMessageRevisions.Add(new ErrorMessageRevisionRecord
        {
            Id = Guid.CreateVersion7(),
            Code = request.Code,
            Culture = request.Culture,
            Title = request.Title,
            Detail = request.Detail,
            Version = newVersion,
            Editor = request.Editor,
            UpdatedAt = updatedAt,
        });
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return newVersion;
    }

    private async Task ValidateAsync(ErrorMessagePublishRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Code) || !request.Code.StartsWith("identity_demo.", StringComparison.Ordinal) ||
            request.Code.Length > 160 || request.Culture is not ("en-US" or "th-TH") ||
            string.IsNullOrWhiteSpace(request.Title) || request.Title.Length > 300 ||
            string.IsNullOrWhiteSpace(request.Detail) || request.Detail.Length > 2000 ||
            string.IsNullOrWhiteSpace(request.Editor) || request.Editor.Length > 100 || request.ExpectedVersion < 1)
            throw new ArgumentException("Invalid message publication request.");

        var slots = ErrorMessageTemplateValidator.Validate(request.Title, request.Detail);
        var otherCulture = request.Culture == "en-US" ? "th-TH" : "en-US";
        var peer = await db.ErrorMessages.AsNoTracking().SingleOrDefaultAsync(
            x => x.Code == request.Code && x.Culture == otherCulture, cancellationToken);
        if (peer is not null && !slots.SequenceEqual(ErrorMessageTemplateValidator.Validate(peer.Title, peer.Detail)))
            throw new ArgumentException("Placeholders must match the other language.");
    }
}

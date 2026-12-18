using LedgerLens.IdentityAccessDemo.Database;
using Microsoft.EntityFrameworkCore;

namespace LedgerLens.IdentityAccessDemo.Infrastructure;

public sealed class IdentityDemoErrorMessageStore(IdentityAccessDemoDbContext db) : IErrorMessageStore
{
    public async Task<ErrorMessageTemplate?> GetAsync(string code, string culture, CancellationToken cancellationToken)
    {
        var message = await db.ErrorMessages.AsNoTracking()
            .SingleOrDefaultAsync(x => x.Code == code && x.Culture == culture, cancellationToken);
        return message is null ? null : new(message.Code, message.Culture, message.Title, message.Detail, message.Version);
    }
}

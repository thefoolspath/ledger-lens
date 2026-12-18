namespace LedgerLens.IdentityAccessDemo.Infrastructure;

public interface IErrorMessageStore
{
    Task<ErrorMessageTemplate?> GetAsync(string code, string culture, CancellationToken cancellationToken);
}

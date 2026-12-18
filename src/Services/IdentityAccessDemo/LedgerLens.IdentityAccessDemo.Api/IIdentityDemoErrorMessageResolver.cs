namespace LedgerLens.IdentityAccessDemo.Api;

public interface IIdentityDemoErrorMessageResolver
{
    Task<ResolvedErrorMessage> ResolveAsync(string code, IReadOnlyList<string> values, CancellationToken cancellationToken);
}

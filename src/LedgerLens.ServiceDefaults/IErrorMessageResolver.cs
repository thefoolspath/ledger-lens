namespace LedgerLens.ServiceDefaults;

public interface IErrorMessageResolver
{
    string Resolve(string code, string member, IReadOnlyList<string>? values = null);
}

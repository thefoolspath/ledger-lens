namespace LedgerLens.ServiceDefaults;

public sealed class PublishedErrorMessageCache
{
    private Dictionary<(string Code, string Culture), PublishedErrorMessage> current = new();
    private long version = -1;

    public long Version => Interlocked.Read(ref version);

    public bool TryGet(string code, string culture, out PublishedErrorMessage? message) =>
        Volatile.Read(ref current).TryGetValue((code, culture), out message);

    public void Replace(IEnumerable<PublishedErrorMessage> messages, long publishedVersion = 0)
    {
        var next = messages.ToDictionary(x => (x.Code, x.Culture));
        Volatile.Write(ref current, next);
        Interlocked.Exchange(ref version, publishedVersion);
    }
}

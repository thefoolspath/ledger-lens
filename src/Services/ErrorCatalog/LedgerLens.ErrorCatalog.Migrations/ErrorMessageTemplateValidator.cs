using System.Text;

namespace LedgerLens.ErrorCatalog.Migrations;

public static class ErrorMessageTemplateValidator
{
    public static IReadOnlyList<int> Validate(string title, string detail)
    {
        if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(detail))
            throw new ArgumentException("Title and detail are required.");
        var slots = Slots(title).Concat(Slots(detail)).Distinct().Order().ToArray();
        if (slots.Length > 8 || slots.Where((slot, index) => slot != index).Any())
            throw new ArgumentException("Numbered placeholders must be contiguous from {0} and use at most eight values.");
        return slots;
    }

    private static IEnumerable<int> Slots(string template)
    {
        _ = CompositeFormat.Parse(template);
        for (var i = 0; i < template.Length; i++)
        {
            if (template[i] != '{') continue;
            if (i + 1 < template.Length && template[i + 1] == '{') { i++; continue; }
            var start = ++i;
            while (i < template.Length && char.IsAsciiDigit(template[i])) i++;
            if (!int.TryParse(template[start..i], out var slot))
                throw new ArgumentException("Invalid numbered placeholder.");
            yield return slot;
            while (i < template.Length && template[i] != '}') i++;
        }
    }
}

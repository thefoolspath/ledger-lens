using System.Text;

namespace LedgerLens.IdentityAccessDemo.Migrations;

public static class ErrorMessageTemplateValidator
{
    public static IReadOnlyList<int> Validate(string title, string detail)
    {
        if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(detail))
            throw new ArgumentException("Title and detail are required.");

        var slots = Slots(title).Concat(Slots(detail)).Distinct().Order().ToArray();
        if (slots.Length > 8 || slots.Where((slot, position) => slot != position).Any())
            throw new ArgumentException("Numbered placeholders must start at {0}, be contiguous, and use at most eight values.");
        return slots;
    }

    private static IEnumerable<int> Slots(string template)
    {
        _ = CompositeFormat.Parse(template);
        var slots = new List<int>();
        for (var index = 0; index < template.Length; index++)
        {
            if (template[index] != '{')
                continue;
            if (index + 1 < template.Length && template[index + 1] == '{')
            {
                index++;
                continue;
            }
            var start = ++index;
            while (index < template.Length && char.IsAsciiDigit(template[index]))
                index++;
            slots.Add(int.Parse(template[start..index], System.Globalization.CultureInfo.InvariantCulture));
            while (index < template.Length && template[index] != '}')
                index++;
        }
        return slots;
    }
}

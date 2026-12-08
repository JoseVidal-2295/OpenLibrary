namespace OpenLibrary.Core.Isbn;

public sealed record IsbnParseResult(IReadOnlyList<string> Valid, IReadOnlyList<string> Invalid);

public static class IsbnListParser
{
    private static readonly char[] Separators = [',', ';', '\r', '\n', '\t'];

    /// <summary>
    /// Extracts ISBNs from free text separated by commas, semicolons, tabs or line breaks.
    /// Duplicates are removed while keeping the original order.
    /// </summary>
    public static IsbnParseResult Parse(string text)
    {
        ArgumentNullException.ThrowIfNull(text);

        var valid = new List<string>();
        var invalid = new List<string>();
        var seen = new HashSet<string>(StringComparer.Ordinal);

        foreach (var token in text.Split(Separators, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var isbn = IsbnValidator.Normalize(token);

            if (!seen.Add(isbn))
            {
                continue;
            }

            if (IsbnValidator.IsValid(isbn))
            {
                valid.Add(isbn);
            }
            else
            {
                invalid.Add(token);
            }
        }

        return new IsbnParseResult(valid, invalid);
    }
}

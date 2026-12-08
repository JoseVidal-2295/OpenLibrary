using System.Globalization;
using OpenLibrary.Core.Books;

namespace OpenLibrary.Core.Export;

/// <summary>
/// Writes lookup results as RFC 4180 compliant CSV.
/// </summary>
public static class BookCsvWriter
{
    private static readonly string[] Header =
    [
        "Row Number",
        "Data Retrieval Type",
        "ISBN",
        "Title",
        "Subtitle",
        "Author Name(s)",
        "Number of Pages",
        "Publish Date",
    ];

    public static async Task WriteAsync(TextWriter writer, IEnumerable<BookLookupResult> results, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(writer);
        ArgumentNullException.ThrowIfNull(results);

        await WriteRowAsync(writer, Header, cancellationToken);

        foreach (var result in results)
        {
            var book = result.Book;

            await WriteRowAsync(
                writer,
                [
                    result.RowNumber.ToString(CultureInfo.InvariantCulture),
                    result.Source.ToString(),
                    book.Isbn,
                    book.Title,
                    book.Subtitle,
                    string.Join(", ", book.Authors),
                    book.NumberOfPages?.ToString(CultureInfo.InvariantCulture) ?? "N/A",
                    book.PublishDate,
                ],
                cancellationToken);
        }

        await writer.FlushAsync(cancellationToken);
    }

    internal static string Escape(string? value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return string.Empty;
        }

        var mustQuote = value.AsSpan().IndexOfAny(",\"\r\n") >= 0;

        return mustQuote ? $"\"{value.Replace("\"", "\"\"", StringComparison.Ordinal)}\"" : value;
    }

    private static Task WriteRowAsync(TextWriter writer, IEnumerable<string?> fields, CancellationToken cancellationToken) =>
        writer.WriteLineAsync(string.Join(",", fields.Select(Escape)).AsMemory(), cancellationToken);
}

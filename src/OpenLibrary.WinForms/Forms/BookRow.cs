using System.ComponentModel;
using OpenLibrary.Core.Books;

namespace OpenLibrary.WinForms.Forms;

internal sealed class BookRow
{
    [DisplayName("Row")]
    public int RowNumber { get; init; }

    [DisplayName("Source")]
    public string Source { get; init; } = string.Empty;

    [DisplayName("ISBN")]
    public string Isbn { get; init; } = string.Empty;

    public string Title { get; init; } = string.Empty;

    public string Subtitle { get; init; } = string.Empty;

    [DisplayName("Author(s)")]
    public string Authors { get; init; } = string.Empty;

    [DisplayName("Pages")]
    public string Pages { get; init; } = string.Empty;

    [DisplayName("Published")]
    public string PublishDate { get; init; } = string.Empty;

    public static BookRow From(BookLookupResult result) => new()
    {
        RowNumber = result.RowNumber,
        Source = result.Source.ToString(),
        Isbn = result.Book.Isbn,
        Title = result.Book.Title,
        Subtitle = result.Book.Subtitle ?? string.Empty,
        Authors = string.Join(", ", result.Book.Authors),
        Pages = result.Book.NumberOfPages?.ToString() ?? "N/A",
        PublishDate = result.Book.PublishDate ?? string.Empty,
    };
}

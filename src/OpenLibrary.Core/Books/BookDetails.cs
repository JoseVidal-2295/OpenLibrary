namespace OpenLibrary.Core.Books;

public sealed record BookDetails(
    string Isbn,
    string Title,
    string? Subtitle,
    IReadOnlyList<string> Authors,
    int? NumberOfPages,
    string? PublishDate);

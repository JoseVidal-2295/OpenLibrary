using System.Net.Http.Json;
using OpenLibrary.Core.Books;

namespace OpenLibrary.Core.Client;

/// <summary>
/// Typed HTTP client for the Open Library Books API.
/// </summary>
/// <remarks>See https://openlibrary.org/dev/docs/api/books.</remarks>
internal sealed class OpenLibraryClient : IOpenLibraryClient
{
    // Keeps the query string well below common URL length limits.
    internal const int MaxIsbnsPerRequest = 50;

    private const string BibKeyPrefix = "ISBN:";

    private readonly HttpClient _httpClient;

    public OpenLibraryClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<IReadOnlyDictionary<string, BookDetails>> GetBooksAsync(
        IReadOnlyCollection<string> isbns,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(isbns);

        var books = new Dictionary<string, BookDetails>(StringComparer.Ordinal);

        foreach (var batch in isbns.Chunk(MaxIsbnsPerRequest))
        {
            var bibKeys = string.Join(",", batch.Select(isbn => BibKeyPrefix + isbn));
            var requestUri = $"api/books?bibkeys={Uri.EscapeDataString(bibKeys)}&format=json&jscmd=data";

            var response = await _httpClient.GetFromJsonAsync<Dictionary<string, OpenLibraryBookDto>>(requestUri, cancellationToken)
                ?? new Dictionary<string, OpenLibraryBookDto>();

            foreach (var isbn in batch)
            {
                if (response.TryGetValue(BibKeyPrefix + isbn, out var dto))
                {
                    books[isbn] = Map(isbn, dto);
                }
            }
        }

        return books;
    }

    private static BookDetails Map(string isbn, OpenLibraryBookDto dto) => new(
        Isbn: isbn,
        Title: dto.Title ?? string.Empty,
        Subtitle: dto.Subtitle,
        Authors: dto.Authors?
            .Select(author => author.Name)
            .OfType<string>()
            .ToList() ?? [],
        NumberOfPages: dto.NumberOfPages,
        PublishDate: dto.PublishDate);
}

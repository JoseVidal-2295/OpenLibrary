using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using OpenLibrary.Core.Books;
using OpenLibrary.Core.Client;

namespace OpenLibrary.Core.Lookup;

/// <summary>
/// Looks up books by ISBN, serving recently retrieved books from an in-memory cache
/// and fetching the rest from Open Library in as few requests as possible.
/// </summary>
public sealed class BookLookupService
{
    private readonly IOpenLibraryClient _client;
    private readonly IMemoryCache _cache;
    private readonly BookLookupOptions _options;

    public BookLookupService(IOpenLibraryClient client, IMemoryCache cache, IOptions<BookLookupOptions> options)
    {
        _client = client;
        _cache = cache;
        _options = options.Value;
    }

    public async Task<BookLookupReport> LookupAsync(IReadOnlyList<string> isbns, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(isbns);

        var cached = new Dictionary<string, BookDetails>(StringComparer.Ordinal);
        var missing = new List<string>();

        foreach (var isbn in isbns)
        {
            if (_cache.TryGetValue(CacheKey(isbn), out BookDetails? book) && book is not null)
            {
                cached[isbn] = book;
            }
            else
            {
                missing.Add(isbn);
            }
        }

        var fetched = missing.Count > 0
            ? await _client.GetBooksAsync(missing, cancellationToken)
            : new Dictionary<string, BookDetails>();

        foreach (var (isbn, book) in fetched)
        {
            _cache.Set(CacheKey(isbn), book, _options.CacheDuration);
        }

        return BuildReport(isbns, cached, fetched);
    }

    private static BookLookupReport BuildReport(
        IReadOnlyList<string> isbns,
        IReadOnlyDictionary<string, BookDetails> cached,
        IReadOnlyDictionary<string, BookDetails> fetched)
    {
        var results = new List<BookLookupResult>();
        var notFound = new List<string>();

        foreach (var isbn in isbns)
        {
            if (cached.TryGetValue(isbn, out var cachedBook))
            {
                results.Add(new BookLookupResult(results.Count + 1, cachedBook, DataSource.Cache));
            }
            else if (fetched.TryGetValue(isbn, out var fetchedBook))
            {
                results.Add(new BookLookupResult(results.Count + 1, fetchedBook, DataSource.Server));
            }
            else
            {
                notFound.Add(isbn);
            }
        }

        return new BookLookupReport(results, notFound);
    }

    private static string CacheKey(string isbn) => $"openlibrary:isbn:{isbn}";
}

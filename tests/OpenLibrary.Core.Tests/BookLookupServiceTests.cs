using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using OpenLibrary.Core.Books;
using OpenLibrary.Core.Client;
using OpenLibrary.Core.Lookup;

namespace OpenLibrary.Core.Tests;

public class BookLookupServiceTests
{
    private readonly FakeOpenLibraryClient _client = new();
    private readonly BookLookupService _service;

    public BookLookupServiceTests()
    {
        _client.Books["0451526538"] = Book("0451526538", "The Adventures of Tom Sawyer");
        _client.Books["9780140328721"] = Book("9780140328721", "Fantastic Mr. Fox");

        _service = new BookLookupService(
            _client,
            new MemoryCache(new MemoryCacheOptions()),
            Options.Create(new BookLookupOptions()));
    }

    [Fact]
    public async Task First_lookup_comes_from_the_server()
    {
        var report = await _service.LookupAsync(["0451526538", "9780140328721"]);

        Assert.All(report.Books, result => Assert.Equal(DataSource.Server, result.Source));
        Assert.Equal(new[] { 1, 2 }, report.Books.Select(result => result.RowNumber));
    }

    [Fact]
    public async Task Repeated_lookups_are_served_from_the_cache()
    {
        await _service.LookupAsync(["0451526538"]);

        var report = await _service.LookupAsync(["0451526538", "9780140328721"]);

        Assert.Equal(DataSource.Cache, report.Books[0].Source);
        Assert.Equal(DataSource.Server, report.Books[1].Source);
        Assert.Equal(new[] { "9780140328721" }, _client.Calls[^1]);
    }

    [Fact]
    public async Task The_client_is_not_called_when_everything_is_cached()
    {
        await _service.LookupAsync(["0451526538"]);

        await _service.LookupAsync(["0451526538"]);

        Assert.Single(_client.Calls);
    }

    [Fact]
    public async Task Unknown_isbns_are_reported_as_not_found()
    {
        var report = await _service.LookupAsync(["0451526538", "080442957X"]);

        Assert.Single(report.Books);
        Assert.Equal(new[] { "080442957X" }, report.NotFound);
    }

    private static BookDetails Book(string isbn, string title) => new(isbn, title, null, ["Author"], 100, "2000");

    private sealed class FakeOpenLibraryClient : IOpenLibraryClient
    {
        public Dictionary<string, BookDetails> Books { get; } = new();

        public List<string[]> Calls { get; } = [];

        public Task<IReadOnlyDictionary<string, BookDetails>> GetBooksAsync(
            IReadOnlyCollection<string> isbns,
            CancellationToken cancellationToken = default)
        {
            Calls.Add([.. isbns]);

            IReadOnlyDictionary<string, BookDetails> found = isbns
                .Where(Books.ContainsKey)
                .ToDictionary(isbn => isbn, isbn => Books[isbn]);

            return Task.FromResult(found);
        }
    }
}

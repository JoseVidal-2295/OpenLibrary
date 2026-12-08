using System.Net;
using System.Text;
using OpenLibrary.Core.Client;

namespace OpenLibrary.Core.Tests;

public class OpenLibraryClientTests
{
    private const string SampleResponse = """
        {
          "ISBN:0451526538": {
            "title": "The Adventures of Tom Sawyer",
            "authors": [ { "name": "Mark Twain", "url": "https://openlibrary.org/authors/OL18319A" } ],
            "number_of_pages": 216,
            "publish_date": "1997"
          },
          "ISBN:9780140328721": {
            "title": "Fantastic Mr. Fox",
            "subtitle": "A Puffin Book",
            "authors": [ { "name": "Roald Dahl" }, { "name": "Quentin Blake" } ],
            "publish_date": "October 1, 1988"
          }
        }
        """;

    [Fact]
    public async Task GetBooksAsync_maps_the_api_response()
    {
        var handler = new StubHandler(SampleResponse);
        var client = CreateClient(handler);

        var books = await client.GetBooksAsync(["0451526538", "9780140328721", "080442957X"]);

        Assert.Equal(2, books.Count);
        Assert.Equal("The Adventures of Tom Sawyer", books["0451526538"].Title);
        Assert.Equal(216, books["0451526538"].NumberOfPages);
        Assert.Equal(new[] { "Roald Dahl", "Quentin Blake" }, books["9780140328721"].Authors);
        Assert.Null(books["9780140328721"].NumberOfPages);
        Assert.False(books.ContainsKey("080442957X"));
    }

    [Fact]
    public async Task GetBooksAsync_requests_all_isbns_with_the_documented_key_prefix()
    {
        var handler = new StubHandler("{}");
        var client = CreateClient(handler);

        await client.GetBooksAsync(["0451526538", "9780140328721"]);

        var request = Assert.Single(handler.Requests);
        var query = Uri.UnescapeDataString(request.Query);
        Assert.Contains("bibkeys=ISBN:0451526538,ISBN:9780140328721", query);
        Assert.Contains("jscmd=data", query);
    }

    [Fact]
    public async Task GetBooksAsync_splits_large_requests_into_batches()
    {
        var handler = new StubHandler("{}");
        var client = CreateClient(handler);
        var isbns = Enumerable.Range(0, OpenLibraryClient.MaxIsbnsPerRequest + 1).Select(i => $"isbn{i}").ToList();

        await client.GetBooksAsync(isbns);

        Assert.Equal(2, handler.Requests.Count);
    }

    private static OpenLibraryClient CreateClient(HttpMessageHandler handler) =>
        new(new HttpClient(handler) { BaseAddress = new Uri("https://openlibrary.org/") });

    private sealed class StubHandler : HttpMessageHandler
    {
        private readonly string _json;

        public StubHandler(string json)
        {
            _json = json;
        }

        public List<Uri> Requests { get; } = [];

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Requests.Add(request.RequestUri!);

            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(_json, Encoding.UTF8, "application/json"),
            });
        }
    }
}

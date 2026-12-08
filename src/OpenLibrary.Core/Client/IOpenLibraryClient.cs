using OpenLibrary.Core.Books;

namespace OpenLibrary.Core.Client;

public interface IOpenLibraryClient
{
    /// <summary>
    /// Retrieves the books that Open Library knows about, keyed by ISBN.
    /// ISBNs that are not found are omitted from the result.
    /// </summary>
    Task<IReadOnlyDictionary<string, BookDetails>> GetBooksAsync(
        IReadOnlyCollection<string> isbns,
        CancellationToken cancellationToken = default);
}

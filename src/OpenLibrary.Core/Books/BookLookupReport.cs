namespace OpenLibrary.Core.Books;

public sealed record BookLookupReport(IReadOnlyList<BookLookupResult> Books, IReadOnlyList<string> NotFound)
{
    public int FromCacheCount => Books.Count(result => result.Source == DataSource.Cache);
}

namespace OpenLibrary.Core.Lookup;

public sealed class BookLookupOptions
{
    /// <summary>
    /// How long a book retrieved from Open Library is served from the local cache.
    /// </summary>
    public TimeSpan CacheDuration { get; set; } = TimeSpan.FromMinutes(10);
}

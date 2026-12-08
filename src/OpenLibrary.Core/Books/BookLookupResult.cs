namespace OpenLibrary.Core.Books;

public sealed record BookLookupResult(int RowNumber, BookDetails Book, DataSource Source);

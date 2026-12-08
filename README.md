# Open Library ISBN Lookup

[![CI](https://github.com/JoseVidal-2295/OpenLibrary/actions/workflows/ci.yml/badge.svg)](https://github.com/JoseVidal-2295/OpenLibrary/actions/workflows/ci.yml)

Windows desktop tool that reads a list of ISBNs from a file, retrieves each book from the
public [Open Library Books API](https://openlibrary.org/dev/docs/api/books) and exports the
results to CSV. Books that were looked up recently are served from an in-memory cache.

## Features

- Reads ISBN-10 and ISBN-13 values separated by commas, semicolons or line breaks
- Validates check digits, ignores duplicates and reports invalid values
- Fetches books in batched requests with automatic retries on transient failures
- Caches results for 10 minutes and shows whether each row came from the server or the cache
- Exports title, subtitle, authors, page count and publish date to RFC 4180 CSV

## Project structure

```
src/
├── OpenLibrary.Core       ISBN parsing, API client, caching and CSV export (no UI dependencies)
└── OpenLibrary.WinForms   Windows Forms front end hosted with the .NET Generic Host
tests/
└── OpenLibrary.Core.Tests xUnit tests; the HTTP layer is stubbed, so no network is needed
```

Key design decisions:

- **Typed `HttpClient`** registered through `IHttpClientFactory`, with the standard resilience
  pipeline from `Microsoft.Extensions.Http.Resilience` (retries, timeouts, circuit breaker).
- **Batch requests.** All uncached ISBNs are sent using the `bibkeys` parameter in groups of 50
  instead of one HTTP call per ISBN.
- **`IMemoryCache`** with an expiration configurable through `BookLookupOptions`.
- **UI-independent core.** File dialogs and message boxes live only in the WinForms project,
  so the core logic can be reused from a console app or web API and is fully unit tested.

## Tech stack

C# 12 · .NET 8 · Windows Forms · HttpClient · System.Text.Json · Microsoft.Extensions (Hosting, Caching, Http.Resilience) · xUnit · GitHub Actions

## Getting started

Requirements: Windows and the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).

```powershell
dotnet run --project src/OpenLibrary.WinForms
```

Example input file:

```text
0451526538, 9780140328721
978-0-14-032872-1
080442957X
```

Run the tests with:

```powershell
dotnet test
```

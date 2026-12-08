using System.Text.Json.Serialization;

namespace OpenLibrary.Core.Client;

/// <summary>
/// Subset of the <c>jscmd=data</c> response of the Open Library Books API.
/// </summary>
internal sealed class OpenLibraryBookDto
{
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    [JsonPropertyName("subtitle")]
    public string? Subtitle { get; init; }

    [JsonPropertyName("authors")]
    public List<OpenLibraryAuthorDto>? Authors { get; init; }

    [JsonPropertyName("number_of_pages")]
    public int? NumberOfPages { get; init; }

    [JsonPropertyName("publish_date")]
    public string? PublishDate { get; init; }
}

internal sealed class OpenLibraryAuthorDto
{
    [JsonPropertyName("name")]
    public string? Name { get; init; }
}

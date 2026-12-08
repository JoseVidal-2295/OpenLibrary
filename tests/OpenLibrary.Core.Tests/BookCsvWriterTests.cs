using OpenLibrary.Core.Books;
using OpenLibrary.Core.Export;

namespace OpenLibrary.Core.Tests;

public class BookCsvWriterTests
{
    [Theory]
    [InlineData("Plain", "Plain")]
    [InlineData("Smith, John", "\"Smith, John\"")]
    [InlineData("The \"Best\" Book", "\"The \"\"Best\"\" Book\"")]
    [InlineData("Line\nBreak", "\"Line\nBreak\"")]
    [InlineData(null, "")]
    public void Escape_follows_rfc_4180(string? value, string expected)
    {
        Assert.Equal(expected, BookCsvWriter.Escape(value));
    }

    [Fact]
    public async Task WriteAsync_writes_a_header_and_one_line_per_book()
    {
        var book = new BookDetails("0451526538", "The Adventures of Tom Sawyer", null, ["Mark Twain"], null, "1876");
        var results = new[] { new BookLookupResult(1, book, DataSource.Server) };
        using var writer = new StringWriter { NewLine = "\n" };

        await BookCsvWriter.WriteAsync(writer, results);

        var lines = writer.ToString().TrimEnd('\n').Split('\n');
        Assert.Equal(2, lines.Length);
        Assert.StartsWith("Row Number,Data Retrieval Type,ISBN", lines[0]);
        Assert.Equal("1,Server,0451526538,The Adventures of Tom Sawyer,,Mark Twain,N/A,1876", lines[1]);
    }
}

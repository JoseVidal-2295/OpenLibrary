using OpenLibrary.Core.Isbn;

namespace OpenLibrary.Core.Tests;

public class IsbnListParserTests
{
    [Fact]
    public void Parses_isbns_separated_by_commas_and_line_breaks()
    {
        var result = IsbnListParser.Parse("0451526538, 9780140328721\r\n080442957X");

        Assert.Equal(new[] { "0451526538", "9780140328721", "080442957X" }, result.Valid);
        Assert.Empty(result.Invalid);
    }

    [Fact]
    public void Removes_duplicates_and_keeps_the_original_order()
    {
        var result = IsbnListParser.Parse("9780140328721,0451526538,978-0-14-032872-1");

        Assert.Equal(new[] { "9780140328721", "0451526538" }, result.Valid);
    }

    [Fact]
    public void Reports_invalid_values()
    {
        var result = IsbnListParser.Parse("0451526538,not-an-isbn,,");

        Assert.Equal(new[] { "0451526538" }, result.Valid);
        Assert.Equal(new[] { "not-an-isbn" }, result.Invalid);
    }
}

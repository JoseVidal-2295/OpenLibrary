using OpenLibrary.Core.Isbn;

namespace OpenLibrary.Core.Tests;

public class IsbnValidatorTests
{
    [Theory]
    [InlineData("0451526538")]
    [InlineData("080442957X")]
    [InlineData("9780451526533")]
    [InlineData("9780140328721")]
    public void Valid_isbns_are_accepted(string isbn)
    {
        Assert.True(IsbnValidator.IsValid(isbn));
    }

    [Theory]
    [InlineData("0451526539")]      // wrong ISBN-10 check digit
    [InlineData("9780140328722")]   // wrong ISBN-13 check digit
    [InlineData("97804515265")]     // wrong length
    [InlineData("ABCDEFGHIJ")]
    [InlineData("X451526538")]      // X is only allowed as the ISBN-10 check digit
    public void Invalid_isbns_are_rejected(string isbn)
    {
        Assert.False(IsbnValidator.IsValid(isbn));
    }

    [Fact]
    public void Normalize_removes_hyphens_and_spaces()
    {
        Assert.Equal("080442957X", IsbnValidator.Normalize("0-8044-2957 x"));
    }
}

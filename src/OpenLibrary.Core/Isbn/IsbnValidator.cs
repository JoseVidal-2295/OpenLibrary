namespace OpenLibrary.Core.Isbn;

public static class IsbnValidator
{
    /// <summary>
    /// Removes hyphens and spaces and upper-cases the ISBN-10 check character.
    /// </summary>
    public static string Normalize(string value)
    {
        ArgumentNullException.ThrowIfNull(value);

        return string.Concat(value.Where(character => character is not ('-' or ' '))).ToUpperInvariant();
    }

    /// <summary>
    /// Validates a normalized ISBN-10 or ISBN-13, including its check digit.
    /// </summary>
    public static bool IsValid(string isbn) => isbn.Length switch
    {
        10 => IsValidIsbn10(isbn),
        13 => IsValidIsbn13(isbn),
        _ => false,
    };

    private static bool IsValidIsbn10(string isbn)
    {
        var sum = 0;

        for (var i = 0; i < 10; i++)
        {
            int digit;

            if (char.IsAsciiDigit(isbn[i]))
            {
                digit = isbn[i] - '0';
            }
            else if (i == 9 && isbn[i] == 'X')
            {
                digit = 10;
            }
            else
            {
                return false;
            }

            sum += (10 - i) * digit;
        }

        return sum % 11 == 0;
    }

    private static bool IsValidIsbn13(string isbn)
    {
        var sum = 0;

        for (var i = 0; i < 13; i++)
        {
            if (!char.IsAsciiDigit(isbn[i]))
            {
                return false;
            }

            var digit = isbn[i] - '0';
            sum += i % 2 == 0 ? digit : digit * 3;
        }

        return sum % 10 == 0;
    }
}

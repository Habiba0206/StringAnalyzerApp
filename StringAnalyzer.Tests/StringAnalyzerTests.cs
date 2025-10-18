using Xunit;

namespace StringAnalyzerApp.Tests;

public class StringAnalyzerTests
{
    private readonly StringAnalyzer _analyzer = new StringAnalyzer();

    #region MaxUnequalConsecutiveChars Tests

    [Theory]
    [InlineData("", 0)]
    [InlineData("a", 1)]
    [InlineData("abcabcabc", 3)]
    [InlineData("aaaaaa", 1)]
    [InlineData("abc123xyz", 9)]
    public void MaxUnequalConsecutiveChars_ReturnsExpectedResults(string input, int expected) 
    {
        // Act
        var result = _analyzer.MaxUnequalConsecutiveChars(input);

        // Assert
        Assert.Equal(expected, result);
    }

    #endregion

    #region MaxConsecutiveIndenticalLetter Tests

    [Theory]
    [InlineData("", 0)]
    [InlineData("a", 1)]
    [InlineData("aabbbcc", 3)]
    [InlineData("123456", 0)]
    [InlineData("aaabbbccc", 3)]
    public void MaxCibsecutiveIdenticalLetter_ReturnsExpectedResults(string input, int expected)
    {
        // Act
        var result = _analyzer.MaxConsecutiveIdenticalLetters(input);

        // Assert
        Assert.Equal(expected, result);
    }

    #endregion

    #region MaxConsecutiveIdenticalDigits Tests

    [Theory]
    [InlineData("", 0)]
    [InlineData("1", 1)]
    [InlineData("112233", 2)]
    [InlineData("abcdef", 0)]
    [InlineData("1112233", 3)]
    public void MaxConsecutiveIdenticalDigits_ReturnsExpectedResults(string input, int expected)
    {
        // Act
        int result = _analyzer.MaxConsecutiveIdenticalDigits(input);

        // Assert
        Assert.Equal(expected, result);
    }

    #endregion
}

using Fundamentals;
using Xunit;

namespace Fundamentals.Tests;

public sealed class InputValidationTests
{
    [Theory]
    [InlineData("0", 0)]
    [InlineData("73", 73)]
    [InlineData("100", 100)]
    public void TryParseScore_AcceptsIntegerScoresInRange(string input, int expected)
    {
        bool succeeded = InputValidation.TryParseScore(input, out int score);

        Assert.True(succeeded);
        Assert.Equal(expected, score);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("seventy")]
    [InlineData("-1")]
    [InlineData("101")]
    public void TryParseScore_RejectsMalformedOrOutOfRangeValues(string? input)
    {
        bool succeeded = InputValidation.TryParseScore(input, out int score);

        Assert.False(succeeded);
        Assert.Equal(0, score);
    }
}

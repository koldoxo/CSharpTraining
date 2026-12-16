using Fundamentals;
using Xunit;

namespace Fundamentals.Tests;

public sealed class GradeEvaluatorTests
{
    [Theory]
    [InlineData(0, Grade.F)]
    [InlineData(59, Grade.F)]
    [InlineData(60, Grade.D)]
    [InlineData(69, Grade.D)]
    [InlineData(70, Grade.C)]
    [InlineData(79, Grade.C)]
    [InlineData(80, Grade.B)]
    [InlineData(89, Grade.B)]
    [InlineData(90, Grade.A)]
    [InlineData(100, Grade.A)]
    public void Evaluate_MapsDocumentedBoundaryScores(int score, Grade expected) =>
        Assert.Equal(expected, GradeEvaluator.Evaluate(score));

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public void Evaluate_ScoreOutsideRange_ThrowsArgumentOutOfRangeException(int score) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => GradeEvaluator.Evaluate(score));
}

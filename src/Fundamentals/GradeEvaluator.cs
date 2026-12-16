namespace Fundamentals;

public enum Grade
{
    F,
    D,
    C,
    B,
    A
}

public static class GradeEvaluator
{
    public static Grade Evaluate(int score)
    {
        if (score is < 0 or > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(score), score, "A score must be from 0 through 100.");
        }

        return score switch
        {
            >= 90 => Grade.A,
            >= 80 => Grade.B,
            >= 70 => Grade.C,
            >= 60 => Grade.D,
            _ => Grade.F
        };
    }
}

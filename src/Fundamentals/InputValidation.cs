namespace Fundamentals;

public static class InputValidation
{
    public static bool TryParseScore(string? input, out int score)
    {
        if (int.TryParse(input, out score) && score is >= 0 and <= 100)
        {
            return true;
        }

        score = 0;
        return false;
    }
}

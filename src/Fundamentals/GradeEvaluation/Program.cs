using Fundamentals;

Console.Write("Enter a score from 0 to 100: ");
string? input = Console.ReadLine();

if (!InputValidation.TryParseScore(input, out int score))
{
    Console.WriteLine("Invalid score. Enter a whole number from 0 through 100.");
    return;
}

Grade grade = GradeEvaluator.Evaluate(score);
string description = grade switch
{
    Grade.A => "excellent",
    Grade.B => "good",
    Grade.C => "satisfactory",
    Grade.D => "a pass",
    Grade.F => "not a pass",
    _ => "unclassified"
};

string result = grade switch
{
    Grade.A => $"A — {description}",
    Grade.B => $"B — {description}",
    Grade.C => $"C — {description}",
    Grade.D => $"D — {description}",
    _ => $"F — {description}"
};

Console.WriteLine($"Score {score}: {result}");

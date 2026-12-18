using Fundamentals;

Console.Write("Enter a score from 0 to 100: ");
string? input = Console.ReadLine();

if (!InputValidation.TryParseScore(input, out int score))
{
    Console.WriteLine("Invalid score. Enter a whole number from 0 through 100.");
    return;
}

Grade grade = GradeEvaluator.Evaluate(score);
string result = grade switch
{
    Grade.A => "A — excellent",
    Grade.B => "B — good",
    Grade.C => "C — satisfactory",
    Grade.D => "D — a pass",
    Grade.F => "F — not a pass",
    _ => "unclassified"
};

Console.WriteLine($"Score {score}: {result}");

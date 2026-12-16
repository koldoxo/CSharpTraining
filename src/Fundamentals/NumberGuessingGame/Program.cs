const int target = 42;
int attempts = 0;

Console.WriteLine("Number Guessing Game");
DemonstrateLoops();
Console.WriteLine("Guess the number from 1 to 100.");

while (true)
{
    Console.Write("Your guess: ");
    string? input = Console.ReadLine();

    if (input is null)
    {
        Console.WriteLine("No input was available. The game has ended.");
        return;
    }

    if (!int.TryParse(input, out int guess))
    {
        Console.WriteLine("Please enter a whole number.");
        continue;
    }

    if (guess is < 1 or > 100)
    {
        Console.WriteLine("Your guess must be between 1 and 100.");
        continue;
    }

    attempts++;

    if (guess == target)
    {
        break;
    }

    Console.WriteLine(guess < target ? "Higher." : "Lower.");
}

Console.WriteLine($"Correct! You guessed {target} in {attempts} valid attempt(s).");

static void DemonstrateLoops()
{
    Console.WriteLine("Loop examples:");

    for (int count = 1; count <= 3; count++)
    {
        Console.WriteLine($"for: {count}");
    }

    int whileCount = 1;
    while (whileCount <= 2)
    {
        Console.WriteLine($"while: {whileCount}");
        whileCount++;
    }

    int doWhileCount = 1;
    do
    {
        Console.WriteLine($"do-while: {doWhileCount}");
        doWhileCount++;
    } while (doWhileCount <= 1);

    foreach (char character in "C#")
    {
        Console.WriteLine($"foreach character: {character}");
    }

    for (int row = 1; row <= 3; row++)
    {
        for (int column = 1; column <= 3; column++)
        {
            Console.Write($"{row * column,3}");
        }

        Console.WriteLine();
    }
}

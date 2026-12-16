Console.WriteLine("Welcome to C# Fundamentals!");
Console.Write("What is your name? ");

string? name = Console.ReadLine();

if (string.IsNullOrWhiteSpace(name))
{
    Console.WriteLine("Hello, learner! Let's get started.");
}
else
{
    Console.WriteLine($"Hello, {name.Trim()}! Welcome to C# Fundamentals.");
}

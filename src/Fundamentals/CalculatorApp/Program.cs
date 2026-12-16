using Fundamentals;

internal static class Program
{
    private static void Main()
    {
        Console.WriteLine("Method-Based Calculator");
        Console.WriteLine("Operations: +  -  *  /");

        if (!TryReadNumber("First number: ", out double left) ||
            !TryReadNumber("Operation (+, -, *, /): ", out char operation) ||
            !TryReadNumber("Second number: ", out double right))
        {
            Console.WriteLine("Input ended or was invalid. Please run the calculator again.");
            return;
        }

        try
        {
            double result = Calculator.Calculate(left, right, operation);
            PrintResult(result, label: "Result");

            int overloadedResult = Calculator.Add(2, 3);
            Console.WriteLine($"Overloaded integer Add example: {overloadedResult}");

            double runningTotal = 0;
            AddToTotal(ref runningTotal, left);
            AddToTotal(ref runningTotal, right);
            Console.WriteLine($"ref accumulator (sum of operands): {runningTotal}");
        }
        catch (DivideByZeroException exception)
        {
            Console.WriteLine(exception.Message);
        }
        catch (ArgumentOutOfRangeException exception)
        {
            Console.WriteLine(exception.Message);
        }
    }

    private static bool TryReadNumber(string prompt, out double value)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();
        return double.TryParse(input, out value);
    }

    private static bool TryReadNumber(string prompt, out char operation)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();
        operation = input is { Length: 1 } ? input[0] : '\0';
        return operation is '+' or '-' or '*' or '/';
    }

    private static void PrintResult(double value, string label = "Answer") => Console.WriteLine($"{label}: {value}");

    private static void AddToTotal(ref double total, double value) => total += value;
}

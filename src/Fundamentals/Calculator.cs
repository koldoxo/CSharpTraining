namespace Fundamentals;

public static class Calculator
{
    public static int Add(int left, int right) => left + right;

    public static double Add(double left, double right) => left + right;

    public static double Subtract(double left, double right) => left - right;

    public static double Multiply(double left, double right) => left * right;

    public static double Divide(double dividend, double divisor)
    {
        if (divisor == 0)
        {
            throw new DivideByZeroException("The divisor cannot be zero.");
        }

        return dividend / divisor;
    }

    public static double Calculate(double left, double right, char operation) => operation switch
    {
        '+' => Add(left, right),
        '-' => Subtract(left, right),
        '*' => Multiply(left, right),
        '/' => Divide(left, right),
        _ => throw new ArgumentOutOfRangeException(nameof(operation), operation, "Unsupported operation.")
    };
}

using Fundamentals;
using Xunit;

namespace Fundamentals.Tests;

public sealed class CalculatorTests
{
    [Fact]
    public void Add_IntegerOverload_ReturnsIntegerSum() =>
        Assert.Equal(5, Calculator.Add(2, 3));

    [Theory]
    [InlineData(7, 3, 10)]
    [InlineData(-2, 5, 3)]
    public void Add_ReturnsSum(double left, double right, double expected) =>
        Assert.Equal(expected, Calculator.Add(left, right));

    [Theory]
    [InlineData(7, 3, 4)]
    [InlineData(2, 5, -3)]
    public void Subtract_ReturnsDifference(double left, double right, double expected) =>
        Assert.Equal(expected, Calculator.Subtract(left, right));

    [Theory]
    [InlineData(7, 3, 21)]
    [InlineData(-2, 5, -10)]
    public void Multiply_ReturnsProduct(double left, double right, double expected) =>
        Assert.Equal(expected, Calculator.Multiply(left, right));

    [Theory]
    [InlineData(8, 2, 4)]
    [InlineData(-9, 3, -3)]
    public void Divide_ReturnsQuotient(double dividend, double divisor, double expected) =>
        Assert.Equal(expected, Calculator.Divide(dividend, divisor));

    [Fact]
    public void Divide_ByZero_ThrowsDivideByZeroException() =>
        Assert.Throws<DivideByZeroException>(() => Calculator.Divide(5, 0));

    [Theory]
    [InlineData('+', 9)]
    [InlineData('-', 5)]
    [InlineData('*', 14)]
    [InlineData('/', 3.5)]
    public void Calculate_DispatchesOperation(char operation, double expected) =>
        Assert.Equal(expected, Calculator.Calculate(7, 2, operation));

    [Fact]
    public void Calculate_UnknownOperation_ThrowsArgumentOutOfRangeException() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Calculator.Calculate(7, 2, '%'));
}

using System.Globalization;

Console.WriteLine("C# Data Types Explorer");
Console.WriteLine("----------------------");

bool isLearning = true;
char section = '1';
string language = "C#";
int wholeNumber = 42;
long largeWholeNumber = 9_000_000_000L;
float singlePrecision = 3.14f;
double doublePrecision = 3.141592653589793;
decimal moneyAmount = 19.99m;

Console.WriteLine($"bool: {isLearning}");
Console.WriteLine($"char: {section}");
Console.WriteLine($"string: {language}");
Console.WriteLine($"int: {wholeNumber}");
Console.WriteLine($"long: {largeWholeNumber}");
Console.WriteLine($"float: {singlePrecision}");
Console.WriteLine($"double: {doublePrecision}");
Console.WriteLine($"decimal: {moneyAmount.ToString("0.00", CultureInfo.InvariantCulture)}");

var inferredDescription = "var infers a compile-time type";
const decimal taxRate = 0.08m;
Console.WriteLine($"var: {inferredDescription}");
Console.WriteLine($"const decimal tax rate: {taxRate:P0}");

int itemCount = 7;
long widenedCount = itemCount;
double fractionalCount = itemCount;
int truncatedCount = (int)fractionalCount;
Console.WriteLine($"Implicit int-to-long conversion: {widenedCount}");
Console.WriteLine($"Implicit int-to-double conversion: {fractionalCount}");
Console.WriteLine($"Explicit double-to-int cast: {truncatedCount}");

int integerDivision = 7 / 2;
double floatingPointDivision = 7 / 2.0;
Console.WriteLine($"Integer division (7 / 2): {integerDivision}");
Console.WriteLine($"Floating-point division (7 / 2.0): {floatingPointDivision}");

// Binary floating-point values are approximate; decimal is designed for base-10 fractions commonly used for money.
decimal subtotal = 0.10m + 0.20m;
Console.WriteLine($"Decimal money example (0.10 + 0.20): {subtotal.ToString("0.00", CultureInfo.InvariantCulture)}");

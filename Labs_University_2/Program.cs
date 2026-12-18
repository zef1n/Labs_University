using Labs_University;

namespace Labs_University_2;

internal static class Program
{
    private static void Main()
    {
        var calculator = new AdvancedCalculator();
        double[] numbers = [2, 5, 5, 8, 9];

        Console.WriteLine($"факториал 5: {calculator.Factorial(5)}");
        Console.WriteLine($"максимум: {calculator.Max(numbers)}");
        Console.WriteLine($"минимум: {calculator.Min(numbers)}");
        Console.WriteLine($"сумма: {calculator.Sum(numbers)}");
        Console.WriteLine($"среднее: {calculator.Average(numbers)}");
        Console.WriteLine($"размах: {calculator.Range(numbers)}");
        Console.WriteLine();

        new AgeReader().Read();
    }
}

namespace Labs_University;

internal static class Program
{
    private static void Main()
    {
        var calculator = new ExtendedCalculator();
        double[] numbers = [2, 5, 5, 8, 9];

        Console.WriteLine($"сумма: {calculator.Sum(numbers)}");
        Console.WriteLine($"среднее: {calculator.Average(numbers)}");
        Console.WriteLine();

        new AgeReader().Read();
    }
}

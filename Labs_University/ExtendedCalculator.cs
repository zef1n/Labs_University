namespace Labs_University;

public class ExtendedCalculator : Calculator
{
    public double Average(double[] numbers)
    {
        return Sum(numbers) / numbers.Length;
    }
}

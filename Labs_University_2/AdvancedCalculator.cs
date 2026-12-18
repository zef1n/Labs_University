using Labs_University;

namespace Labs_University_2;

internal class AdvancedCalculator : ExtendedCalculator
{
    public double Range(double[] numbers)
    {
        return Max(numbers) - Min(numbers);
    }
}

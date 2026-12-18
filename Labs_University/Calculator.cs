namespace Labs_University;

public class Calculator
{
    public double Sum(double[] numbers)
    {
        var sum = 0.0;
        foreach (var number in numbers)
            sum += number;
        return sum;
    }

    public double Max(double[] numbers)
    {
        var max = numbers[0];
        foreach (var number in numbers)
            if (number > max)
                max = number;
        return max;
    }

    public double Min(double[] numbers)
    {
        var min = numbers[0];
        foreach (var number in numbers)
            if (number < min)
                min = number;
        return min;
    }

    public long Factorial(int n)
    {
        long factorial = 1;
        for (var i = 2; i <= n; i++)
            factorial *= i;
        return factorial;
    }
}

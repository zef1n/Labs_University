using System; 
namespace Labs_University;

public class Main
{
    
    public double Sum(double[] numbers) {
        var result = 0.0;
        foreach (var elm in numbers) 
            result += elm;
        return result;
    }

    public double Max(double[] numbers)
    {
        var result = numbers[0];
        foreach (var elm in numbers)
            if (elm > result)
                result = elm;
        return result;
    }
    public double Min(double[] numbers)
    {
        var result = numbers[0];
        foreach (var elm in numbers)
            if (elm < result)
                result = elm;
        return result;
    }

    public double Factorial(int number)
    {
        var result = 1;
        for (var i = number; i > 1; i--)
            result *= i;
        return result;
    }
}
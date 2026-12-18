namespace Labs_University;

public class AgeReader
{
    public int Read()
    {
        while (true)
        {
            Console.Write("сколько вам лет? ");
            var input = Console.ReadLine();

            if (int.TryParse(input, out var age) && age >= 0)
            {
                Console.WriteLine($"ваш возраст: {age}");
                return age;
            }

            Console.WriteLine("введите целое неотрицательное число");
        }
    }
}

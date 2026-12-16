namespace Labs_University;
public class GUIConsole
{
    public int Console()
    {
        int age;

        while (true)
        {
            System.Console.Write("сколько вам лет? ");
            string answer = System.Console.ReadLine();
            

            age = int.Parse(answer);

            if (age >= 0)
            {
                break;
            }

            System.Console.WriteLine("введите целое неотрицательное число");
        }

        System.Console.WriteLine($"ваш возраст: {age}");
        return age;
    }
}

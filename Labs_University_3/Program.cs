namespace Labs_University_3;

internal static class Program
{
    private static string? AskQuestion(string question)
    {
        string? answer = "";

        while (answer == "")
        {
            Console.Write(question + " ");
            answer = Console.ReadLine();
        }

        return answer;
    }
    
    private static void Main()
    {
        Console.WriteLine("заполните анкету");
        Console.WriteLine();

        string? name = AskQuestion("как вас зовут?");
        if (name == null)
            return;

        string? age = AskQuestion("сколько вам лет?");
        if (age == null)
            return;

        string? city = AskQuestion("в каком городе вы живёте?");
        if (city == null)
            return;

        string? hobby = AskQuestion("чем вы любите заниматься в свободное время?");
        if (hobby == null)
            return;

        Console.WriteLine("ваша анкета");
        Console.WriteLine("имя: " + name);
        Console.WriteLine("воззраст: " + age);
        Console.WriteLine("город: " + city);
        Console.WriteLine("хобби: " + hobby);
    }


}

namespace Labs_University_3;

internal static class Program
{
    private static void Main()
    {
        Console.WriteLine("заполните анкету");

        var name = ConsolePrompt.Ask("как вас зовут?");
        if (name == null)
            return;

        var age = ConsolePrompt.Ask("сколько вам лет?");
        if (age == null)
            return;

        var city = ConsolePrompt.Ask("в каком городе вы живёте?");
        if (city == null)
            return;

        var hobby = ConsolePrompt.Ask("чем вы любите заниматься в свободное время?");
        if (hobby == null)
            return;

        Console.WriteLine();
        Console.WriteLine("ваша анкета");
        Console.WriteLine($"имя: {name}");
        Console.WriteLine($"возраст: {age}");
        Console.WriteLine($"город: {city}");
        Console.WriteLine($"хобби: {hobby}");
    }
}

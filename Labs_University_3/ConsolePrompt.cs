namespace Labs_University_3;

internal static class ConsolePrompt
{
    public static string? Ask(string question)
    {
        while (true)
        {
            Console.Write(question + " ");
            var answer = Console.ReadLine();

            if (answer == null || answer.Trim() != "")
                return answer?.Trim();
        }
    }
}

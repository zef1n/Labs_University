namespace Labs_University;
public class GUIConsole
{
    public void Console()
    {
        string age = "";

        while (age == "")
        {
            System.Console.Write("Сколько тебе лет? ");
            age = System.Console.ReadLine();
        }

        if (age != null)
        {
            System.Console.WriteLine("Твой возраст: " + age);
        }
    }
}

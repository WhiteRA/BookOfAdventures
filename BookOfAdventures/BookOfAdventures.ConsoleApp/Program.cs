namespace BookOfAdventures.ConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int skill = 10;
            int stamina = 18;
            int luck = 9;
            Console.WriteLine($"""
                === ЛИСТ ПЕРСОНАЖА ===

                Мастерство: {skill}
                Выносливость: {stamina}
                Удачливость: {luck}
                """);
        }
    }
}

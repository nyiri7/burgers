using burgers.Entities;

public static class InputService
{

    private static void PrintOptions(List<string> options)
    {
        for (int i = 0; i < options.Count; i++)
            Console.WriteLine($"{i + 1} - {options[i]}");

        Console.WriteLine($"{options.Count + 1} - Done");
        Console.WriteLine($"{options.Count + 2} - Cancel");
    }

    public static int GetInput(List<IBase> options)
    {
        return GetInput(options.Select(option => option.Name).ToList());
    }

    // true = yes, false = no (or Done), null = cancel
    public static bool? AskYesNo(string question)
    {
        Console.WriteLine(question);
        List<string> options = new List<string> { "Yes", "No" };
        int choice = GetInput(options);

        if (choice == options.Count + 1)
            return null;
        return choice == 0;
    }

    public static int GetInput(List<string> options)
    {
        PrintOptions(options);

        while (true)
        {
            Console.Write("Please choose: ");
            string? input = Console.ReadLine()?.Trim();
            if (int.TryParse(input, out int number) && number >= 1 && number <= options.Count + 2)
                return number - 1;
            Console.WriteLine($"Invalid input. Please enter a number between 1 and {options.Count + 2}.");
        }
    }
}

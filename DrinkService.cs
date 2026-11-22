namespace burgers.Services;
using burgers.Entities;
using burgers.Repositories;

public static class DrinkService
{
    public static void AddDrink(Order order)
    {
        DrinkRepository repository = new DrinkRepository();
        List<IBase> drinks = repository.GetDrinks();

        Console.WriteLine("Choose a drink:");
        int drinkChoice = InputService.GetInput(drinks);
        if (drinkChoice >= drinks.Count)
        {
            Console.WriteLine("Drink cancelled.");
            return;
        }

        IBase drink = drinks[drinkChoice];

        bool? straw = AskYesNo("Do you want a straw?");
        if (straw == null)
        {
            Console.WriteLine("Drink cancelled.");
            return;
        }
        if (straw == true)
            drink = new Straw(drink);

        bool? cup = AskYesNo("Do you want a plastic cup?");
        if (cup == null)
        {
            Console.WriteLine("Drink cancelled.");
            return;
        }
        if (cup == true)
            drink = new PlasticCup(drink);

        order.Items.Add(drink);
        Console.WriteLine($"Added drink: {drink.Name} ({drink.Price})");
    }

    // true = yes, false = no (or Done), null = cancel
    private static bool? AskYesNo(string question)
    {
        Console.WriteLine(question);
        List<string> options = new List<string> { "Yes", "No" };
        int choice = InputService.GetInput(options);

        if (choice == options.Count + 1)
            return null;
        return choice == 0;
    }
}

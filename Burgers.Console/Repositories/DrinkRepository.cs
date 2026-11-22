namespace Burgers.Console.Repositories;
using Burgers.Domain;
using Burgers.Domain.Drinks;

public class DrinkRepository
{
    private readonly List<Drink> drinks = new List<Drink>
    {
        new Drink("cola", 500, true),
        new Drink("lemonade", 450, true),
        new Drink("orange juice", 550, false),
        new Drink("iced tea", 400, true),
        new Drink("water", 250, false)
    };

    public List<IBase> GetDrinks()
    {
        List<IBase> result = new List<IBase>();

        foreach (Drink drink in drinks)
        {
            IBase decorated = drink;

            if (drink.RequiresIce)
                decorated = new Ice(decorated);

            result.Add(decorated);
        }

        return result;
    }
}

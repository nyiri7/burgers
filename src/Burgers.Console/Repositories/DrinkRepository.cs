namespace Burgers.Console.Repositories;
using Burgers.Domain;
using Burgers.Domain.Drinks;

public class DrinkRepository
{
    private readonly List<IBase> drinks = new List<IBase>
    {
        new Ice(new Drink("cola", 500)),
        new Ice(new Drink("lemonade", 450)),
        new Drink("orange juice", 550),
        new Ice(new Drink("iced tea", 400)),
        new Drink("water", 250)
    };

    public List<IBase> GetDrinks()
    {
        return new List<IBase>(drinks);
    }
}

namespace Burgers.Domain.Drinks;

public class Drink : IBase
{
    public int Price { get; set; }
    public string Name { get; set; }
    public bool RequiresIce { get; set; }

    public Drink(string name, int price, bool requiresIce = false)
    {
        Name = name;
        Price = price;
        RequiresIce = requiresIce;
    }
}

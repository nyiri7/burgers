namespace Burgers.Domain.Drinks;

public class Drink : IBase
{
    public int Price { get; set; }
    public string Name { get; set; }

    public Drink(string name, int price)
    {
        Name = name;
        Price = price;
    }
}

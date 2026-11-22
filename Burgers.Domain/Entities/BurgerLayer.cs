namespace Burgers.Domain.Burgers;

public class BurgerLayer : IBase
{
    public string Name { get; set; }
    public int Price { get; set; }
    public LayerType Type { get; set; }

    public BurgerLayer(string name, int price, LayerType type)
    {
        Name = name;
        Price = price;
        Type = type;
    }
}
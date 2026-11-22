namespace Burgers.Domain.Burgers;

public class Burger : IBase
{
    public int Price { get; set; }
    public string Name { get; set; }

    public List<BurgerLayer> Layers { get; } = new();

    public Burger(string name)
    {
        Name = name;
    }
}

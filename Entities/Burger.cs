namespace burgers.Entities;

public class Burger : IBase
{
    public int Price { get; set; }
    public string Name { get; set; }

    public List<string> Layers { get; } = new();

    public Burger(string name)
    {
        Name = name;
    }
}

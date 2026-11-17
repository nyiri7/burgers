namespace burgers.Entities;

public abstract class Decorator : IBase
{
    public IBase Base { get; set; }

    public Decorator(IBase baseItem)
    {
        Base = baseItem;
    }

    public int Price { get; set; }
    public string Name { get; set; }
}
namespace Burgers.Domain.Drinks;

public abstract class DrinkDecorator : IBase
{
    protected readonly IBase _drink;

    protected DrinkDecorator(IBase drink)
    {
        _drink = drink;
    }

    protected abstract string Extra { get; }
    protected abstract int ExtraPrice { get; }

    public string Name => $"{_drink.Name}, {Extra}";
    public int Price => _drink.Price + ExtraPrice;
}

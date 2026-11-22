namespace Burgers.Domain.Drink;

public class PlasticCup : DrinkDecorator
{
    public PlasticCup(IBase drink) : base(drink) { }

    protected override string Extra => "plastic cup";
    protected override int ExtraPrice => 100;
}

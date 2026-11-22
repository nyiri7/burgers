namespace Burgers.Domain.Drink;

public class Ice : DrinkDecorator
{
    public Ice(IBase drink) : base(drink) { }

    protected override string Extra => "ice";
    protected override int ExtraPrice => 50;
}

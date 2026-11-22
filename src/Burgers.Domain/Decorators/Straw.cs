namespace Burgers.Domain.Drinks;

public class Straw : DrinkDecorator
{
    public Straw(IBase drink) : base(drink) { }

    protected override string Extra => "straw";
    protected override int ExtraPrice => 20;
}

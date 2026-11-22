namespace Burgers.Domain.Burgers;

public class BurgerBuilder
{
    private readonly Burger burger;

    public BurgerBuilder(string name) => burger = new Burger(name);

    public BurgerBuilder Bun(string type, int price){
        burger.Layers.Add(new BurgerLayer(type, price, LayerType.Bun));
        burger.Price += price;
        return this;
    }


    public BurgerBuilder AddLayer(string name, int price)
    {
        burger.Layers.Add(new BurgerLayer(name, price, LayerType.General));
        burger.Price += price;
        return this;
    }

    private BurgerBuilder RemoveLayer(string name, int price)
    {
        var layer = burger.Layers.FirstOrDefault(l => l.Name == name);
        if (layer != null)
        {
            burger.Layers.Remove(layer);
            burger.Price -= price;
        }
        return this;
    }

    public Burger Build() => burger;
}

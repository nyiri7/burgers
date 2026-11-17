using burgers.Entities;
class BurgerBuilder
{
    private readonly Burger burger;

    public BurgerBuilder(string name) => burger = new Burger(name);

    public BurgerBuilder Bun(string type)    => AddLayer($"{type} bun", 300);
    public BurgerBuilder Meat(string type)   => AddLayer($"{type} patty", 900);
    public BurgerBuilder Cheese(string type) => AddLayer($"{type} cheese", 200);
    public BurgerBuilder Sauce(string type)  => AddLayer($"{type} sauce", 100);
    public BurgerBuilder Veggies()           => AddLayer("lettuce, tomato", 150);

    private BurgerBuilder AddLayer(string name, int price)
    {
        burger.Layers.Add(name);
        burger.Price += price;
        return this;
    }

    private BurgerBuilder RemoveLayer(string name, int price)
    {
        burger.Layers.Remove(name);
        burger.Price -= price;
        return this;
    }

    public Burger Build() => burger;
}

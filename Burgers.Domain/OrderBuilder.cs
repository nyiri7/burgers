namespace Burgers.Domain.Orders;

public class OrderBuilder
{
    private readonly Order order;

    public OrderBuilder(string name) => order = new Order(name);

    public OrderBuilder Add(IBase item)
    {
        order.Items.Add(item);
        return this;
    }

    public OrderBuilder Remove(IBase item)
    {
        order.Items.Remove(item);
        return this;
    }

    public Order Build() => order;
}

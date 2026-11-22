namespace Burgers.Domain.Orders;

public class Order : IBase
{
    public List<IBase> Items { get; } = new List<IBase>();
    public string Name { get; }
    public int Price => Items.Sum(item => item.Price);
    public OrderState State { get; set; } = new NewState();

    public Order(string name)
    {
        Name = name;
    }

    public void Next() => State.Next(this);
    public void Cancel() => State.Cancel(this);
}

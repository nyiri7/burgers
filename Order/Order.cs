using burgers.Entities;

public class Order : IBase
{
    public List<IBase> Items { get; } = new List<IBase>();
    public string Name { get; }
    public int Price => Items.Sum(item => item.Price);
    public OrderStatus Status { get; set; }

    public Order(string name)
    {
        Name = name;
        Status = OrderStatus.New;
    }
}

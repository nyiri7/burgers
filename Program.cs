using burgers.Entities;
using burgers.Services;

List<Order> orders = new List<Order>();

while (true)
{
    Console.WriteLine();
    int choice = InputService.GetInput(new List<string> { "Orders", "New order" });

    if (choice == 0)
        OrderService.ViewOrders(orders);
    else if (choice == 1)
        orders.Add(OrderService.MakeOrder(orders.Count + 1));
    else
        break;
}

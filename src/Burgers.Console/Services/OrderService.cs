namespace Burgers.Console.Services;
using Burgers.Domain;
using Burgers.Domain.Orders;
using Console = System.Console;

public static class OrderService
{
    public static void ViewOrders(List<Order> orders)
    {
        if (orders.Count == 0)
        {
            Console.WriteLine("There are no orders yet.");
            return;
        }

        foreach (Order order in orders)
        {
            Console.WriteLine($"{order.Name} - {order.State} - {order.Items.Count} items, total {order.Price}");
            foreach (IBase item in order.Items)
                Console.WriteLine($"   {item.Name} ({item.Price})");
        }
    }
}

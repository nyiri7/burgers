namespace burgers.Services;
using burgers.Entities;

public static class OrderService
{
    public static Order MakeOrder(int number)
    {
        Order order = new OrderBuilder($"Table {number}").Build();
        Console.WriteLine($"New order: {order.Name}, State: {order.State}");

        while (true)
        {
            Console.WriteLine("What would you like?");
            Console.WriteLine("1 - Drink");
            Console.WriteLine("2 - Burger");
            Console.WriteLine("3 - Done");
            Console.Write("Choice: ");

            string? choice = Console.ReadLine()?.Trim();

            if (choice == "1")
            {
                AddDrink(order);
                break;
            }
            if (choice == "2")
            {
                AddBurger(order);
                break;
            }
            if (choice == "3")
                break;
            Console.WriteLine("Please enter 1, 2, or 3.");
        }

        Console.WriteLine($"Total: {order.Price}");

        while (order.State is not CompletedState)
        {
            order.Next();
            Console.WriteLine($"State: {order.State}");
        }

        Console.WriteLine($"Order {order.Name} closed with {order.Items.Count} items, total {order.Price}.");
        return order;
    }
    private static void AddDrink(Order order) =>
        throw new NotImplementedException("Ordering a drink is not implemented yet.");

    private static void AddBurger(Order order) =>
        throw new NotImplementedException("Ordering a burger is not implemented yet.");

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
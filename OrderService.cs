namespace burgers.Services;
using burgers.Entities;

public static class OrderService
{
    public static Order MakeOrder(int number)
    {
        Order order = new OrderBuilder($"Table {number}").Build();
        Console.WriteLine($"New order: {order.Name}, State: {order.State}");

        Console.WriteLine("What would you like?");
        int choice = InputService.GetInput(new List<string> { "Drink", "Burger" });

        if (choice == 0)
            AddDrink(order);
        else if (choice == 1)
            BurgerService.AddBurger(order);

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
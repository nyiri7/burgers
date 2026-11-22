namespace burgers.Services;
using burgers.Entities;

public static class OrderService
{
    public static Order MakeOrder(int number)
    {
        Order order = new OrderBuilder($"Table {number}").Build();
        Console.WriteLine($"New order: {order.Name}, State: {order.State}");

        IBase drink = new PlasticCup(new Straw(new Ice(new Drink("Cola", 400))));
        order.Items.Add(drink);
        Console.WriteLine($"Added drink: {drink.Name} ({drink.Price})");

        IBase burger = new BurgerBuilder("Cheeseburger")
            .Bun("sesame", 300)
            .AddLayer("beef patty", 900)
            .AddLayer("cheddar", 200)
            .AddLayer("lettuce", 100)
            .Build();
        order.Items.Add(burger);
        Console.WriteLine($"Added burger: {burger.Name} ({burger.Price})");

        Console.WriteLine($"Total: {order.Price}");

        while (order.State is not CompletedState)
        {
            order.Next();
            Console.WriteLine($"State: {order.State}");
        }

        Console.WriteLine($"Order {order.Name} closed with {order.Items.Count} items, total {order.Price}.");
        return order;
    }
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
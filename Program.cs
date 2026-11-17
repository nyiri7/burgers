using burgers.Entities;

Order order = new OrderBuilder("Table 5").Build();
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

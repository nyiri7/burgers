using Burgers.Console.Repositories;
using Burgers.Console.Services;
using Burgers.Domain;
using Burgers.Domain.Orders;
using Burgers.Domain.Burgers;
using Burgers.Domain.Drinks;

List<Order> orders = new List<Order>();
int nextNumber = 1;

while (true)
{
    Console.WriteLine();
    int choice = InputService.GetInput(new List<string> { "Orders", "New order", "Cancel order" });

    if (choice == 0)
        OrderService.ViewOrders(orders);
    else if (choice == 1)
    {
        Order? order = NewOrder(nextNumber);
        if (order != null)
        {
            orders.Add(order);
            nextNumber++;
        }
    }
    else if (choice == 2)
        CancelOrder();
    else
        break;
}

void CancelOrder()
{
    if (orders.Count == 0)
    {
        Console.WriteLine("There are no orders yet.");
        return;
    }

    Console.WriteLine("Which order do you want to cancel?");
    int choice = InputService.GetInput(orders.Select(order => $"{order.Name} - {order.State} - {order.Price}").ToList());
    if (choice >= orders.Count)
    {
        Console.WriteLine("Nothing was cancelled.");
        return;
    }

    Order removed = orders[choice];
    orders.RemoveAt(choice);
    Console.WriteLine($"Order {removed.Name} cancelled.");
}

Order? NewOrder(int number)
{
    OrderBuilder builder = new OrderBuilder($"Table {number}");
    Console.WriteLine($"New order: Table {number}");

    while (true)
    {
        Console.WriteLine("What would you like?");
        int choice = InputService.GetInput(new List<string> { "Drink", "Burger" });

        if (choice == 0)
            AddDrink(builder);
        else if (choice == 1)
            AddBurger(builder);
        else if (choice == 2)
            break;
        else
        {
            Console.WriteLine("Order cancelled.");
            return null;
        }
    }

    Order order = builder.Build();
    if (order.Items.Count == 0)
    {
        Console.WriteLine("Order has no items, nothing was placed.");
        return null;
    }

    Console.WriteLine($"Order {order.Name} placed with {order.Items.Count} items, total {order.Price}, State: {order.State}");
    return order;
}

void AddDrink(OrderBuilder order)
{
    DrinkRepository repository = new DrinkRepository();
    List<IBase> drinks = repository.GetDrinks();

    Console.WriteLine("Choose a drink:");
    int drinkChoice = InputService.GetInput(drinks);
    if (drinkChoice == drinks.Count)
    {
        Console.WriteLine("No drink chosen.");
        return;
    }
    if (drinkChoice == drinks.Count + 1)
    {
        Console.WriteLine("Drink cancelled.");
        return;
    }

    IBase drink = drinks[drinkChoice];

    int straw = InputService.AskYesNo("Do you want a straw?");
    if (straw == 3)
    {
        Console.WriteLine("Drink cancelled.");
        return;
    }
    if (straw == 0)
        drink = new Straw(drink);

    if (straw != 2)
    {
        int cup = InputService.AskYesNo("Do you want a plastic cup?");
        if (cup == 3)
        {
            Console.WriteLine("Drink cancelled.");
            return;
        }
        if (cup == 0)
            drink = new PlasticCup(drink);
    }

    order.Add(drink);
    Console.WriteLine($"Added drink: {drink.Name} ({drink.Price})");
}

void AddBurger(OrderBuilder order)
{
    LayerRepository repository = new LayerRepository();
    BurgerBuilder builder = new BurgerBuilder("Burger");
    List<BurgerLayer> layers = repository.GetLayers();

    List<BurgerLayer> buns = repository.GetBuns();
    int bunDone = buns.Count;
    int bunCancel = buns.Count + 1;

    Console.WriteLine("Choose a bun:");
    int bunChoice = InputService.GetInput(buns.ToList<IBase>());
    if (bunChoice == bunDone)
    {
        Console.WriteLine("No bun chosen.");
        return;
    }
    if (bunChoice == bunCancel)
    {
        Console.WriteLine("Burger cancelled.");
        return;
    }

    BurgerLayer bun = buns[bunChoice];
    builder.Bun(bun.Name, bun.Price);

    int done = layers.Count;
    int cancel = layers.Count + 1;

    List<string> added = new List<string>();
    while (true)
    {
        Console.WriteLine("Add a layer:");
        int layerChoice = InputService.GetInput(layers.ToList<IBase>());

        if (layerChoice == cancel)
        {
            Console.WriteLine("Burger cancelled.");
            return;
        }
        if (layerChoice == done)
            break;

        BurgerLayer layer = layers[layerChoice];
        builder.AddLayer(layer.Name, layer.Price);
        added.Add(layer.Name);
    }

    Burger burger = builder.Build();
    order.Add(burger);
    string layersText = added.Count > 0 ? $", {string.Join(", ", added)}" : "";
    Console.WriteLine($"Added burger: {bun.Name} bun{layersText} ({burger.Price})");
}

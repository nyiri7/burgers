namespace burgers.Services;
using burgers.Entities;
using burgers.Repositories;

public static class BurgerService
{
    
    public static void AddBurger(Order order)
    {
        LayerRepository repository = new LayerRepository();
        BurgerBuilder builder = new BurgerBuilder("Burger");
        List<BurgerLayer> layers = repository.GetLayers();

        List<BurgerLayer> buns = repository.GetBuns();
        int bunDone = buns.Count;
        int bunCancel = buns.Count + 1;

        Console.WriteLine("Choose a bun:");
        int bunChoice = InputService.GetInput(buns.ToList<IBase>());
        if (bunChoice == bunCancel || bunChoice == bunDone)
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
        order.Items.Add(burger);
        Console.WriteLine($"Added burger: {bun.Name} bun, {string.Join(", ", added)} ({burger.Price})");
    }
}

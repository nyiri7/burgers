using burgers.Entities;
Console.WriteLine("Hello, World!");

IBase myBurger = new BurgerBuilder("My burger")
    .Bun("sesame")
    .Meat("beef")
    .Meat("beef")
    .Cheese("cheddar")
    .Sauce("BBQ")
    .Build();
Console.WriteLine($"Burger: {myBurger.Name}, Price: {myBurger.Price}");

using burgers.Entities;
Console.WriteLine("Hello, World!");

IBase myBurger = new BurgerBuilder("My burger")
    .Bun("sesame", 300).Build();
Console.WriteLine($"Burger: {myBurger.Name}, Price: {myBurger.Price}");

using burgers.Entities;
Console.WriteLine("Hello, World!");

IBase myBurger = new BurgerBuilder("My burger")
    .Bun("sesame", 300).Build();
Console.WriteLine($"Burger: {myBurger.Name}, Price: {myBurger.Price}");

IBase myDrink = new PlasticCup(new Straw(new Ice(new Drink("Cola", 400))));
Console.WriteLine($"Drink: {myDrink.Name}, Price: {myDrink.Price}");

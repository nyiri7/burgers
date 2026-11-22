using burgers.Entities;
using burgers.Services;

List<Order> orders = new List<Order>();

while (true)
{
    Console.WriteLine();
    Console.WriteLine("1 - Orders");
    Console.WriteLine("2 - New order");
    Console.WriteLine("0 - Exit");
    Console.Write("Choice: ");

    string? choice = Console.ReadLine()?.Trim();

    if (choice == "1")
        OrderService.ViewOrders(orders);
    else if (choice == "2")
        orders.Add(OrderService.MakeOrder(orders.Count + 1));
    else if (choice == "0" || choice == null)
        break;
    else
        Console.WriteLine("Please enter 1 or 2.");
}





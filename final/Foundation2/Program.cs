using System;

class Program
{
    private static List<Order> _orders = new List<Order>();
    static void Main()
    {
        PopulateOrders();
        DisplayOrders();
    }
    //idk whats the best way to populate objects, trying a couple dif ways on each program.cs (ai is teaching me)
    static void PopulateOrders()
    {
        Address address1 = new Address("412 Maple Street", "Austin", "TX", "USA");
        Customer customer1 = new Customer("Jordan Taylor", address1);
        List<Product> products1 = new()
        {
            new Product("Mechanical Keyboard", 101, 85, 1),
            new Product("Wireless Mouse", 102, 40, 2),
            new Product("USB-C Hub", 103, 30, 1)
        };
        _orders.Add(new Order(customer1, products1));

        Address address2 = new Address("78 Queen Street West", "Toronto", "ON", "Canada");
        Customer customer2 = new Customer("Claire Beaumont", address2);
        List<Product> products2 = new()
        {
            new Product("27-Inch 4K Monitor", 204, 320, 1),
            new Product("Monitor Desk Arm", 205, 65, 1)
        };
        _orders.Add(new Order(customer2, products2));

        Address address3 = new Address("1950 Pine Avenue", "Seattle", "WA", "USA");
        Customer customer3 = new Customer("Marcus Bennett", address3);
        List<Product> products3 = new()
        {
            new Product("Noise-Canceling Headphones", 301, 150, 1),
            new Product("Braided Audio Cable", 302, 12, 3),
            new Product("Desk Microphone", 303, 95, 1)
        };
        _orders.Add(new Order(customer3, products3));
    }
    static void DisplayOrders()
    {
        foreach (Order order in _orders)
        {
            order.Display();
            Console.Write("\n");
        }
    }
}
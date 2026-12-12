class Order
{
    private Customer _customer;
    private List<Product> _products = new List<Product>();
    public Order(Customer customer, List<Product> products)
    {
        _customer = customer;
        _products = products;
    }
    private int ShippingCost()
    {
        if (_customer.IsInUsa())
        {
            return 5;
        }
        return 35;
    }
    public int TotalCost()
    {
        int totalCost = ShippingCost();
        foreach (Product product in _products)
        {
            totalCost += product.TotalCost();
        }
        return totalCost;
    }
    public string PackingLabel()
    {
        string label = "Packing Label: ";
        foreach (Product product in _products)
        {
            label += $"{product.GetDescription()}, ";
        }
        label = label[..^2];
        return label;
    }
    public string ShippingLabel()
    {
        string label = $"Shipping Label: {_customer.GetDescription()}";
        return label;
    }
    public void Display()
    {
        Console.WriteLine($"{ShippingLabel()}\nHas ordered:\n{PackingLabel()}\nTotal cost is: ${TotalCost()}");
    }
}
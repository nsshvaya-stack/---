namespace WinFormsApp1.Models;

public class Service
{
    public string Name { get; set; }
    public double BasePrice { get; set; }

    public Service(string name, double basePrice)
    {
        Name = name;
        BasePrice = basePrice;
    }
    public Service() { }
}
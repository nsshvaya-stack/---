using System;

namespace WinFormsApp1.Models;

public class Sale
{
    public Client Client { get; set; }
    public Service Service { get; set; }
    public DateTime Date { get; set; }
    public double FinalPrice { get; set; }

    public Sale(Client client, Service service, DateTime date)
    {
        Client = client;
        Service = service;
        Date = date;
        
        // Полиморфизм в действии (скидка зависит от типа клиента)
        double discount = Client.GetDiscount(); 
        FinalPrice = Service.BasePrice - (Service.BasePrice * discount);
    }

    public Sale() { }
}
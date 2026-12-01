namespace WinFormsApp1.Models;

public class ExternalClient : Client
{
    public ExternalClient(string fullName) : base(fullName, "Сторонний посетитель") { }
    public ExternalClient() : base() { }

    public override double GetDiscount() { return 0; }
}
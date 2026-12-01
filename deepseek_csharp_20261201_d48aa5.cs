namespace WinFormsApp1.Models;

public class StaffClient : Client
{
    public StaffClient(string fullName) : base(fullName, "Сотрудник ПолесГУ") { }
    public StaffClient() : base() { }

    public override double GetDiscount() { return 0.20; }
}
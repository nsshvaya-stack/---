namespace WinFormsApp1.Models;

public class StudentClient : Client
{
    public StudentClient(string fullName) : base(fullName, "Студент ПолесГУ") { }
    public StudentClient() : base() { }

    public override double GetDiscount() { return 0.30; }
}
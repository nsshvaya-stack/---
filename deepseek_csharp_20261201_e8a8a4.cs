using System;

namespace WinFormsApp1.Models;

public class Expense
{
    public string Purpose { get; set; }
    public double Amount { get; set; }
    public DateTime Date { get; set; }

    public Expense(string purpose, double amount, DateTime date)
    {
        Purpose = purpose;
        Amount = amount;
        Date = date;
    }
    public Expense() { }
}
using System;
using System.Collections.Generic;
using System.Linq;

namespace WinFormsApp1.Models;

public class Report
{
    public static double CalculateRevenue(List<Sale> sales, DateTime start, DateTime end)
    {
        return sales.Where(s => s.Date >= start && s.Date <= end).Sum(s => s.FinalPrice);
    }

    public static double CalculateExpenses(List<Expense> expenses, DateTime start, DateTime end)
    {
        return expenses.Where(e => e.Date >= start && e.Date <= end).Sum(e => e.Amount);
    }

    public static double CalculateProfit(double revenue, double expenses)
    {
        return revenue - expenses;
    }

    public static double CalculateProfitability(double profit, double expenses)
    {
        if (expenses == 0) return 0;
        return (profit / expenses) * 100;
    }
}
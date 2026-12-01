using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using WinFormsApp1.Models;

namespace WinFormsApp1.Data;

public class AppData
{
    public List<Client> Clients { get; set; } = new();
    public List<Service> Services { get; set; } = new();
    public List<Sale> Sales { get; set; } = new();
    public List<Expense> Expenses { get; set; } = new();
}

public static class DataManager
{
    private static string filePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "database.json");

    public static AppData Load()
    {
        if (!File.Exists(filePath)) return new AppData();
        try
        {
            string json = File.ReadAllText(filePath);
            var options = new JsonSerializerOptions { IncludeFields = true };
            return JsonSerializer.Deserialize<AppData>(json, options) ?? new AppData();
        }
        catch { return new AppData(); }
    }

    public static void Save(AppData data)
    {
        var options = new JsonSerializerOptions { WriteIndented = true, IncludeFields = true };
        string json = JsonSerializer.Serialize(data, options);
        File.WriteAllText(filePath, json);
    }
}
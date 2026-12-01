using System;

namespace WinFormsApp1.Models;

// Базовый класс: Клиент
public class Client
{
    // Инкапсуляция: поля скрыты
    private string _fullName;
    private string _category;

    // Свойства для доступа
    public string FullName
    {
        get { return _fullName; }
        set { _fullName = value; }
    }

    public string Category
    {
        get { return _category; }
        set { _category = value; }
    }

    // Конструктор
    public Client(string fullName, string category)
    {
        FullName = fullName;
        Category = category;
    }

    // Пустой конструктор для JSON
    public Client() { }

    // Виртуальный метод для расчета скидки (Полиморфизм)
    public virtual double GetDiscount()
    {
        return 0;
    }

    public override string ToString()
    {
        return $"{FullName} ({Category})";
    }
}
using System.Collections.Generic;
using PoolSystem.Models;

namespace PoolSystem.Data
{
    /// <summary>
    /// Класс «Данные приложения» — в-memory контейнер всех списков предметной области.
    /// Загружается из файла данных один раз при старте и сохраняется по запросу.
    /// </summary>
    public class AppData
    {
        /// <summary>Список клиентов бассейна.</summary>
        public List<Client> Clients { get; set; }

        /// <summary>Список услуг бассейна.</summary>
        public List<Service> Services { get; set; }

        /// <summary>Журнал продаж.</summary>
        public List<Sale> Sales { get; set; }

        /// <summary>Список расходов.</summary>
        public List<Expense> Expenses { get; set; }

        /// <summary>
        /// Конструктор класса: создает пустой набор данных.
        /// </summary>
        public AppData()
        {
            Clients = new List<Client>();
            Services = new List<Service>();
            Sales = new List<Sale>();
            Expenses = new List<Expense>();
        }
    }
}

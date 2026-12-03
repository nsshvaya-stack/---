using System;
using System.Collections.Generic;
using PoolSystem.Models;

namespace PoolSystem.Data
{
    /// <summary>
    /// Класс «Демонстрационные данные». Формирует начальный набор данных
    /// (услуги, клиенты, продажи, расходы) при первом запуске приложения,
    /// чтобы программа была готова к работе и тестированию сразу.
    /// </summary>
    public static class DemoData
    {
        /// <summary>
        /// Создает демонстрационный набор данных.
        /// </summary>
        /// <returns>Наполненный объект <see cref="AppData"/>.</returns>
        public static AppData Create()
        {
            AppData data = new AppData();

            FillServices(data);
            FillClients(data);
            FillSales(data);
            FillExpenses(data);

            return data;
        }

        /// <summary>Заполняет список услуг.</summary>
        private static void FillServices(AppData data)
        {
            data.Services.Add(new Service("Разовое посещение (2 часа)", "Посещение", 12.00m));
            data.Services.Add(new Service("Абонемент на 8 посещений", "Абонемент", 70.00m));
            data.Services.Add(new Service("Индивидуальное занятие с тренером", "Услуга", 25.00m));
            data.Services.Add(new Service("Аренда шезлонга", "Прокат", 5.00m));
            data.Services.Add(new Service("Сауна (30 минут)", "Услуга", 9.00m));
        }

        /// <summary>Заполняет список клиентов.</summary>
        private static void FillClients(AppData data)
        {
            data.Clients.Add(new StudentClient("Иванов Иван Иванович"));
            data.Clients.Add(new StudentClient("Петрова Мария Сергеевна"));
            data.Clients.Add(new StaffClient("Сидоров Алексей Павлович"));
            data.Clients.Add(new ExternalClient("Козловская Ольга Николаевна"));
        }

        /// <summary>Заполняет журнал продаж (даты — относительно текущего момента).</summary>
        private static void FillSales(AppData data)
        {
            Client student1 = data.Clients[0];
            Client student2 = data.Clients[1];
            Client staff = data.Clients[2];
            Client external = data.Clients[3];

            Service visit = data.Services[0];
            Service subscription = data.Services[1];
            Service trainer = data.Services[2];
            Service sauna = data.Services[4];

            DateTime now = DateTime.Now;

            data.Sales.Add(new Sale(student1, visit, now.AddDays(-6).AddHours(17)));
            data.Sales.Add(new Sale(student2, subscription, now.AddDays(-5).AddHours(18)));
            data.Sales.Add(new Sale(staff, visit, now.AddDays(-3).AddHours(19)));
            data.Sales.Add(new Sale(external, trainer, now.AddDays(-2).AddHours(16)));
            data.Sales.Add(new Sale(student1, sauna, now.AddDays(-1).AddHours(20)));
            data.Sales.Add(new Sale(staff, subscription, now.AddHours(-3)));
        }

        /// <summary>Заполняет список расходов.</summary>
        private static void FillExpenses(AppData data)
        {
            DateTime now = DateTime.Now;

            data.Expenses.Add(new Expense("Оплата электроэнергии", 420.00m, now.AddDays(-6)));
            data.Expenses.Add(new Expense("Закупка химикатов для воды", 185.50m, now.AddDays(-4)));
            data.Expenses.Add(new Expense("Обслуживание системы фильтрации", 96.00m, now.AddDays(-1)));
        }
    }
}

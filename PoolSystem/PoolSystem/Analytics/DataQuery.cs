using System;
using System.Collections.Generic;
using System.Linq;
using PoolSystem.Models;

namespace PoolSystem.Analytics
{
    /// <summary>
    /// Специальный класс «Поиск и сортировка данных».
    /// Одиноковые операции поиска и сортировки вынесены в отдельные методы;
    /// обрабатываемые списки передаются в качестве параметров.
    /// Пустые (не заданные) параметры поиска означают отсутствие соответствующего условия.
    /// </summary>
    public static class DataQuery
    {
        // ======================= Клиенты =======================

        /// <summary>
        /// Поиск клиентов по ФИО (часть строки), категории и минимальной скидке.
        /// </summary>
        public static List<Client> SearchClients(List<Client> clients, string namePattern, string category, decimal minDiscount)
        {
            IEnumerable<Client> query = clients ?? new List<Client>();

            if (!string.IsNullOrWhiteSpace(namePattern))
            {
                query = query.Where(c => Contains(c.FullName, namePattern));
            }
            if (!string.IsNullOrWhiteSpace(category))
            {
                query = query.Where(c => c.Category == category);
            }

            query = query.Where(c => c.GetDiscount() >= minDiscount);

            return query.ToList();
        }

        /// <summary>Сортировка клиентов по ФИО (по возрастанию).</summary>
        public static List<Client> SortClientsByName(List<Client> clients)
        {
            return (clients ?? new List<Client>()).OrderBy(c => c.FullName).ToList();
        }

        /// <summary>Сортировка клиентов по убыванию скидки.</summary>
        public static List<Client> SortClientsByDiscount(List<Client> clients)
        {
            return (clients ?? new List<Client>())
                   .OrderByDescending(c => c.GetDiscount())
                   .ThenBy(c => c.FullName)
                   .ToList();
        }

        // ======================= Услуги =======================

        /// <summary>
        /// Поиск услуг по названию (часть строки), типу и диапазону цен.
        /// </summary>
        public static List<Service> SearchServices(List<Service> services, string namePattern, string serviceType, decimal? priceFrom, decimal? priceTo)
        {
            IEnumerable<Service> query = services ?? new List<Service>();

            if (!string.IsNullOrWhiteSpace(namePattern))
            {
                query = query.Where(s => Contains(s.Name, namePattern));
            }
            if (!string.IsNullOrWhiteSpace(serviceType))
            {
                query = query.Where(s => s.ServiceType == serviceType);
            }
            if (priceFrom.HasValue)
            {
                query = query.Where(s => s.BasePrice >= priceFrom.Value);
            }
            if (priceTo.HasValue)
            {
                query = query.Where(s => s.BasePrice <= priceTo.Value);
            }

            return query.ToList();
        }

        /// <summary>Сортировка услуг по цене (по возрастанию).</summary>
        public static List<Service> SortServicesByPrice(List<Service> services)
        {
            return (services ?? new List<Service>()).OrderBy(s => s.BasePrice).ToList();
        }

        /// <summary>Сортировка услуг по названию (по возрастанию).</summary>
        public static List<Service> SortServicesByName(List<Service> services)
        {
            return (services ?? new List<Service>()).OrderBy(s => s.Name).ToList();
        }

        // ======================= Продажи =======================

        /// <summary>
        /// Поиск продаж по ФИО клиента (часть строки), названию услуги и диапазону дат.
        /// </summary>
        public static List<Sale> SearchSales(List<Sale> sales, string clientPattern, string servicePattern, DateTime? dateFrom, DateTime? dateTo)
        {
            IEnumerable<Sale> query = sales ?? new List<Sale>();

            if (!string.IsNullOrWhiteSpace(clientPattern))
            {
                query = query.Where(s => Contains(s.ClientFullName, clientPattern));
            }
            if (!string.IsNullOrWhiteSpace(servicePattern))
            {
                query = query.Where(s => Contains(s.ServiceName, servicePattern));
            }
            if (dateFrom.HasValue)
            {
                query = query.Where(s => s.Date >= dateFrom.Value.Date);
            }
            if (dateTo.HasValue)
            {
                query = query.Where(s => s.Date < dateTo.Value.Date.AddDays(1));
            }

            return query.ToList();
        }

        /// <summary>Сортировка продаж по дате (сначала новые).</summary>
        public static List<Sale> SortSalesByDate(List<Sale> sales)
        {
            return (sales ?? new List<Sale>())
                   .OrderByDescending(s => s.Date)
                   .ToList();
        }

        /// <summary>Сортировка продаж по сумме (по убыванию).</summary>
        public static List<Sale> SortSalesByAmount(List<Sale> sales)
        {
            return (sales ?? new List<Sale>())
                   .OrderByDescending(s => s.FinalPrice)
                   .ThenByDescending(s => s.Date)
                   .ToList();
        }

        /// <summary>Отбор продаж за период (границы включительно).</summary>
        public static List<Sale> FilterSalesByPeriod(List<Sale> sales, DateTime from, DateTime to)
        {
            IEnumerable<Sale> query = sales ?? new List<Sale>();

            return query.Where(s => s.Date >= from.Date && s.Date < to.Date.AddDays(1))
                        .ToList();
        }

        // ======================= Расходы =======================

        /// <summary>
        /// Поиск расходов по назначению (часть строки), диапазону сумм и диапазону дат.
        /// </summary>
        public static List<Expense> SearchExpenses(List<Expense> expenses, string purposePattern, decimal? amountFrom, decimal? amountTo, DateTime? dateFrom, DateTime? dateTo)
        {
            IEnumerable<Expense> query = expenses ?? new List<Expense>();

            if (!string.IsNullOrWhiteSpace(purposePattern))
            {
                query = query.Where(e => Contains(e.Purpose, purposePattern));
            }
            if (amountFrom.HasValue)
            {
                query = query.Where(e => e.Amount >= amountFrom.Value);
            }
            if (amountTo.HasValue)
            {
                query = query.Where(e => e.Amount <= amountTo.Value);
            }
            if (dateFrom.HasValue)
            {
                query = query.Where(e => e.Date >= dateFrom.Value.Date);
            }
            if (dateTo.HasValue)
            {
                query = query.Where(e => e.Date < dateTo.Value.Date.AddDays(1));
            }

            return query.ToList();
        }

        /// <summary>Сортировка расходов по дате (сначала новые).</summary>
        public static List<Expense> SortExpensesByDate(List<Expense> expenses)
        {
            return (expenses ?? new List<Expense>())
                   .OrderByDescending(e => e.Date)
                   .ToList();
        }

        /// <summary>Сортировка расходов по сумме (по убыванию).</summary>
        public static List<Expense> SortExpensesByAmount(List<Expense> expenses)
        {
            return (expenses ?? new List<Expense>())
                   .OrderByDescending(e => e.Amount)
                   .ToList();
        }

        /// <summary>Отбор расходов за период (границы включительно).</summary>
        public static List<Expense> FilterExpensesByPeriod(List<Expense> expenses, DateTime from, DateTime to)
        {
            IEnumerable<Expense> query = expenses ?? new List<Expense>();

            return query.Where(e => e.Date >= from.Date && e.Date < to.Date.AddDays(1))
                        .ToList();
        }

        /// <summary>
        /// Проверка вхождения образца в строку без учета регистра.
        /// </summary>
        private static bool Contains(string source, string pattern)
        {
            if (string.IsNullOrEmpty(source))
            {
                return false;
            }
            return source.IndexOf(pattern.Trim(), StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}

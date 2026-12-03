using System;
using System.Collections.Generic;
using System.Linq;
using PoolSystem.Models;

namespace PoolSystem.Analytics
{
    /// <summary>
    /// Специальный класс «Финансовый калькулятор» — ядро индивидуального задания.
    /// Выполняет расчет экономических показателей автоматизированной системы:
    /// выручки, расходов, прибыли, рентабельности, среднего чека и др.
    /// Класс не хранит данные: обрабатываемые списки передаются в качестве параметров.
    /// </summary>
    public static class FinancialCalculator
    {
        /// <summary>
        /// Выручка от продаж — сумма итоговых цен всех продаж.
        /// </summary>
        /// <param name="sales">Продажи за выбранный период.</param>
        /// <returns>Выручка, руб.</returns>
        public static decimal CalculateRevenue(IEnumerable<Sale> sales)
        {
            if (sales == null)
            {
                return 0m;
            }
            return sales.Sum(s => s.FinalPrice);
        }

        /// <summary>
        /// Расходы — сумма всех затрат за выбранный период.
        /// </summary>
        /// <param name="expenses">Расходы за выбранный период.</param>
        /// <returns>Сумма расходов, руб.</returns>
        public static decimal CalculateExpenses(IEnumerable<Expense> expenses)
        {
            if (expenses == null)
            {
                return 0m;
            }
            return expenses.Sum(e => e.Amount);
        }

        /// <summary>
        /// Прибыль — разница между выручкой и расходами.
        /// </summary>
        public static decimal CalculateProfit(decimal revenue, decimal expenses)
        {
            return revenue - expenses;
        }

        /// <summary>
        /// Рентабельность — отношение прибыли к расходам в процентах.
        /// </summary>
        public static decimal CalculateProfitability(decimal profit, decimal expenses)
        {
            if (expenses == 0m)
            {
                return 0m;
            }
            return Math.Round(profit / expenses * 100m, 2);
        }

        /// <summary>
        /// Средний чек — средняя сумма одной продажи.
        /// </summary>
        public static decimal CalculateAverageCheck(decimal revenue, int salesCount)
        {
            if (salesCount <= 0)
            {
                return 0m;
            }
            return Math.Round(revenue / salesCount, 2);
        }

        /// <summary>
        /// Сумма предоставленных клиентам скидок.
        /// </summary>
        public static decimal CalculateTotalDiscounts(IEnumerable<Sale> sales)
        {
            if (sales == null)
            {
                return 0m;
            }
            return sales.Sum(s => s.BasePrice - s.FinalPrice);
        }

        /// <summary>
        /// Количество продаж за период.
        /// </summary>
        public static int CalculateSalesCount(IEnumerable<Sale> sales)
        {
            if (sales == null)
            {
                return 0;
            }
            return sales.Count();
        }

        /// <summary>
        /// Поиск самой доходной услуги (по сумме выручки).
        /// </summary>
        /// <returns>Название услуги и ее выручка либо «—», если продаж не было.</returns>
        public static string FindTopService(IEnumerable<Sale> sales)
        {
            if (sales == null)
            {
                return "—";
            }

            var top = sales.GroupBy(s => s.ServiceName)
                           .OrderByDescending(g => g.Sum(s => s.FinalPrice))
                           .FirstOrDefault();

            if (top == null)
            {
                return "—";
            }

            return top.Key + " (" + top.Sum(s => s.FinalPrice).ToString("0.00") + " руб.)";
        }
    }
}

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using PoolSystem.Models;

namespace PoolSystem.Analytics
{
    /// <summary>
    /// Класс «Построитель текстовых отчетов» — формирует текстовое содержимое
    /// отчетов и журналов для сохранения в текстовый файл по запросу пользователя.
    /// </summary>
    public static class TextReportBuilder
    {
        private const string Separator =
            "------------------------------------------------------------";

        /// <summary>
        /// Построение отчета об экономических показателях за период.
        /// </summary>
        /// <param name="sales">Все продажи приложения.</param>
        /// <param name="expenses">Все расходы приложения.</param>
        /// <param name="start">Начало периода.</param>
        /// <param name="end">Конец периода (включительно).</param>
        /// <returns>Текст отчета.</returns>
        public static string BuildEconomicReport(List<Sale> sales, List<Expense> expenses, DateTime start, DateTime end)
        {
            List<Sale> salesInPeriod = DataQuery.FilterSalesByPeriod(sales, start, end);
            List<Expense> expensesInPeriod = DataQuery.FilterExpensesByPeriod(expenses, start, end);

            decimal revenue = FinancialCalculator.CalculateRevenue(salesInPeriod);
            decimal expensesTotal = FinancialCalculator.CalculateExpenses(expensesInPeriod);
            decimal profit = FinancialCalculator.CalculateProfit(revenue, expensesTotal);
            decimal profitability = FinancialCalculator.CalculateProfitability(profit, expensesTotal);
            decimal averageCheck = FinancialCalculator.CalculateAverageCheck(revenue, salesInPeriod.Count);
            decimal discounts = FinancialCalculator.CalculateTotalDiscounts(salesInPeriod);
            string topService = FinancialCalculator.FindTopService(salesInPeriod);

            StringBuilder builder = new StringBuilder();
            builder.AppendLine("ОТЧЕТ О ЭКОНОМИЧЕСКИХ ПОКАЗАТЕЛЯХ");
            builder.AppendLine("Автоматизированная система «Бассейн ПолесГУ»");
            builder.AppendLine("Период: " + start.ToString("dd.MM.yyyy") + " — " + end.ToString("dd.MM.yyyy"));
            builder.AppendLine(Separator);
            builder.AppendLine("Выручка от продаж:            " + FormatMoney(revenue) + " руб.");
            builder.AppendLine("Расходы:                      " + FormatMoney(expensesTotal) + " руб.");
            builder.AppendLine("Прибыль:                      " + FormatMoney(profit) + " руб.");
            builder.AppendLine("Рентабельность:               " + FormatMoney(profitability) + " %");
            builder.AppendLine("Количество продаж:            " + salesInPeriod.Count);
            builder.AppendLine("Средний чек:                  " + FormatMoney(averageCheck) + " руб.");
            builder.AppendLine("Сумма предоставленных скидок: " + FormatMoney(discounts) + " руб.");
            builder.AppendLine("Самая доходная услуга:        " + topService);
            builder.AppendLine();
            builder.AppendLine("ДЕТАЛИЗАЦИЯ ПРОДАЖ ЗА ПЕРИОД");
            builder.AppendLine(Separator);

            AppendSales(builder, salesInPeriod);

            return builder.ToString();
        }

        /// <summary>
        /// Построение журнала продаж.
        /// </summary>
        /// <param name="sales">Продажи для включения в журнал.</param>
        /// <returns>Текст журнала.</returns>
        public static string BuildSalesJournal(List<Sale> sales)
        {
            List<Sale> ordered = DataQuery.SortSalesByDate(sales ?? new List<Sale>());

            StringBuilder builder = new StringBuilder();
            builder.AppendLine("ЖУРНАЛ ПРОДАЖ");
            builder.AppendLine("Автоматизированная система «Бассейн ПолесГУ»");
            builder.AppendLine("Сформирован: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm"));
            builder.AppendLine(Separator);

            AppendSales(builder, ordered);

            builder.AppendLine(Separator);
            builder.AppendLine("Итого продаж: " + ordered.Count +
                               " на сумму " + FormatMoney(FinancialCalculator.CalculateRevenue(ordered)) + " руб.");

            return builder.ToString();
        }

        /// <summary>
        /// Построение списка расходов.
        /// </summary>
        /// <param name="expenses">Расходы для включения в список.</param>
        /// <returns>Текст списка расходов.</returns>
        public static string BuildExpensesList(List<Expense> expenses)
        {
            List<Expense> ordered = DataQuery.SortExpensesByDate(expenses ?? new List<Expense>());

            StringBuilder builder = new StringBuilder();
            builder.AppendLine("СПИСОК РАСХОДОВ");
            builder.AppendLine("Автоматизированная система «Бассейн ПолесГУ»");
            builder.AppendLine("Сформирован: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm"));
            builder.AppendLine(Separator);

            if (ordered.Count == 0)
            {
                builder.AppendLine("Расходы отсутствуют.");
            }

            foreach (Expense expense in ordered)
            {
                builder.AppendLine(expense.Date.ToString("dd.MM.yyyy") + " | " + expense.Purpose + " | " + FormatMoney(expense.Amount) + " руб.");
            }

            builder.AppendLine(Separator);
            builder.AppendLine("Итого расходов: " + FormatMoney(FinancialCalculator.CalculateExpenses(ordered)) + " руб.");

            return builder.ToString();
        }

        /// <summary>
        /// Добавляет в отчет детализацию продаж либо сообщение об отсутствии продаж.
        /// </summary>
        private static void AppendSales(StringBuilder builder, List<Sale> sales)
        {
            if (sales.Count == 0)
            {
                builder.AppendLine("Продажи за выбранный период отсутствуют.");
                return;
            }

            foreach (Sale sale in sales)
            {
                builder.AppendLine(sale.Date.ToString("dd.MM.yyyy HH:mm") + " | " +
                                   sale.ClientFullName + " (" + sale.ClientCategory + ") | " +
                                   sale.ServiceName + " | скидка " +
                                   (sale.DiscountRate * 100m).ToString("0") + " % | " +
                                   FormatMoney(sale.FinalPrice) + " руб.");
            }
        }

        /// <summary>
        /// Форматирование денежной суммы (два знака после запятой).
        /// </summary>
        private static string FormatMoney(decimal value)
        {
            return value.ToString("0.00", CultureInfo.CurrentCulture);
        }
    }
}

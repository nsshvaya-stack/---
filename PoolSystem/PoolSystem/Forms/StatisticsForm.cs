using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using PoolSystem.Analytics;
using PoolSystem.Data;
using PoolSystem.Exceptions;
using PoolSystem.Models;

namespace PoolSystem.Forms
{
    /// <summary>
    /// Панель с включенной двойной буферизацией: диаграммы перерисовываются
    /// без мерцания. Небольшой пример собственного класса-наследника Panel.
    /// </summary>
    internal sealed class DoubleBufferedPanel : Panel
    {
        public DoubleBufferedPanel()
        {
            DoubleBuffered = true;
        }
    }

    /// <summary>
    /// Модуль «Статистика»: ключевые экономические показатели за выбранный
    /// период, столбчатая диаграмма выручки по месяцам, круговая диаграмма
    /// структуры выручки по услугам, рейтинг клиентов и выгрузка помесячной
    /// статистики в CSV-файл.
    /// </summary>
    public partial class StatisticsForm : Form
    {
        private static readonly Color ProfitGreen = Color.FromArgb(0, 110, 60);
        private static readonly Color LossRed = Color.FromArgb(178, 34, 34);
        private static readonly Color ValueNavy = Color.FromArgb(15, 118, 110);

        // Данные для диаграмм (заполняются при пересчете)
        private string[] _barLabels = new string[0];
        private decimal[] _barValues = new decimal[0];
        private string[] _pieLabels = new string[0];
        private decimal[] _pieValues = new decimal[0];

        // Помесячные строки для выгрузки в CSV: месяц, выручка, расходы, прибыль
        private List<string[]> _monthRows = new List<string[]>();

        /// <summary>
        /// Конструктор окна «Статистика».
        /// </summary>
        public StatisticsForm()
        {
            InitializeComponent();
            FillPeriods();
            Recalculate();
        }

        // ==================== Период и пересчет ====================

        /// <summary>Заполняет список периодов отчетной выборки.</summary>
        private void FillPeriods()
        {
            cmbPeriod.Items.AddRange(new object[]
            {
                "За 3 месяца", "За 6 месяцев", "За 12 месяцев", "Всё время"
            });
            cmbPeriod.SelectedIndex = 1;
        }

        /// <summary>Возвращает количество месяцев в выбранном периоде (-1 — всё время).</summary>
        private int GetPeriodMonths()
        {
            switch (cmbPeriod.SelectedIndex)
            {
                case 0: return 3;
                case 1: return 6;
                case 2: return 12;
                default: return -1;
            }
        }

        /// <summary>Выполняет пересчет показателей, диаграмм и рейтинга клиентов.</summary>
        private void cmbPeriod_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recalculate();
        }

        /// <summary>Кнопка «Пересчитать» — обновляет данные за период.</summary>
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            Recalculate();
            SetStatus("Показатели пересчитаны.");
        }

        /// <summary>Рассчитывает показатели и перерисовывает диаграммы.</summary>
        private void Recalculate()
        {
            List<Sale> allSales = DataManager.Data.Sales;
            List<Expense> allExpenses = DataManager.Data.Expenses;

            DateTime end = DateTime.Today;
            int months = GetPeriodMonths();

            DateTime start;
            if (months < 0)
            {
                start = allSales.Count > 0
                    ? allSales.Min(s => s.Date)
                    : end.AddMonths(-1);
            }
            else
            {
                start = end.AddMonths(-months);
            }

            List<Sale> sales = DataQuery.FilterSalesByPeriod(allSales, start, end);
            List<Expense> expenses = DataQuery.FilterExpensesByPeriod(allExpenses, start, end);

            decimal revenue = FinancialCalculator.CalculateRevenue(sales);
            decimal expenseSum = FinancialCalculator.CalculateExpenses(expenses);
            decimal profit = FinancialCalculator.CalculateProfit(revenue, expenseSum);
            decimal profitability = FinancialCalculator.CalculateProfitability(profit, expenseSum);
            int salesCount = FinancialCalculator.CalculateSalesCount(sales);
            decimal averageCheck = FinancialCalculator.CalculateAverageCheck(revenue, salesCount);
            decimal discounts = FinancialCalculator.CalculateTotalDiscounts(sales);
            int activeCards = SubscriptionStore.Cards.Count(c => c.IsActive);

            SetKpi(lblRevenueValue, revenue.ToString("0.00") + " руб.", ValueNavy);
            SetKpi(lblExpensesValue, expenseSum.ToString("0.00") + " руб.", LossRed);
            SetKpi(lblProfitValue, profit.ToString("0.00") + " руб.",
                   profit >= 0m ? ProfitGreen : LossRed);
            SetKpi(lblProfitabilityValue, profitability.ToString("0.0") + " %", ValueNavy);
            SetKpi(lblSalesCountValue, salesCount.ToString(), ValueNavy);
            SetKpi(lblAverageCheckValue, averageCheck.ToString("0.00") + " руб.", ValueNavy);
            SetKpi(lblDiscountsValue, discounts.ToString("0.00") + " руб.", ValueNavy);
            SetKpi(lblActiveCardsValue, activeCards.ToString(), ValueNavy);

            BuildBarData(sales, start, end);
            BuildPieData(sales);
            BuildTopClients(sales);

            lblGenerated.Text = "Данные актуальны на: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm");
            lblCount.Text = "Продаж в периоде: " + sales.Count +
                            " | Расходов: " + expenses.Count;

            pnlBar.Invalidate();
            pnlPie.Invalidate();
        }

        /// <summary>Устанавливает значение показателя и его цвет.</summary>
        private static void SetKpi(Label valueLabel, string text, Color color)
        {
            valueLabel.Text = text;
            valueLabel.ForeColor = color;
        }

        // ==================== Данные диаграмм ====================

        /// <summary>Строит помесячные данные выручки и расходов для диаграмм и CSV.</summary>
        private void BuildBarData(List<Sale> sales, DateTime start, DateTime end)
        {
            // Ограничение: не более 24 столбцов (иначе подписи сливаются)
            DateTime firstMonth = new DateTime(start.Year, start.Month, 1);
            DateTime limit = end.AddMonths(-23);
            if (firstMonth < limit)
            {
                firstMonth = new DateTime(limit.Year, limit.Month, 1);
            }

            _barLabels = new string[0];
            _barValues = new decimal[0];
            _monthRows = new List<string[]>();

            // Суммы по месяцам: выручка и расходы
            Dictionary<DateTime, decimal> revenueByMonth = new Dictionary<DateTime, decimal>();
            foreach (Sale sale in sales)
            {
                DateTime key = new DateTime(sale.Date.Year, sale.Date.Month, 1);
                decimal current;
                revenueByMonth.TryGetValue(key, out current);
                revenueByMonth[key] = current + sale.FinalPrice;
            }

            Dictionary<DateTime, decimal> expensesByMonth = new Dictionary<DateTime, decimal>();
            foreach (Expense expense in DataManager.Data.Expenses)
            {
                if (expense.Date < firstMonth || expense.Date > end)
                {
                    continue;
                }
                DateTime key = new DateTime(expense.Date.Year, expense.Date.Month, 1);
                decimal current;
                expensesByMonth.TryGetValue(key, out current);
                expensesByMonth[key] = current + expense.Amount;
            }

            List<string> labels = new List<string>();
            List<decimal> values = new List<decimal>();

            for (DateTime month = firstMonth; month <= end; month = month.AddMonths(1))
            {
                decimal monthRevenue;
                revenueByMonth.TryGetValue(month, out monthRevenue);
                decimal monthExpenses;
                expensesByMonth.TryGetValue(month, out monthExpenses);
                decimal monthProfit = monthRevenue - monthExpenses;

                labels.Add(month.ToString("MM.yy"));
                values.Add(monthRevenue);
                _monthRows.Add(new[]
                {
                    month.ToString("MM.yyyy"),
                    monthRevenue.ToString("0.00"),
                    monthExpenses.ToString("0.00"),
                    monthProfit.ToString("0.00")
                });
            }

            _barLabels = labels.ToArray();
            _barValues = values.ToArray();
        }

        /// <summary>Строит структуру выручки по услугам (топ-6 и «Прочие»).</summary>
        private void BuildPieData(List<Sale> sales)
        {
            var groups = sales
                .GroupBy(s => s.ServiceName)
                .Select(g => new { Name = g.Key, Total = g.Sum(s => s.FinalPrice) })
                .OrderByDescending(g => g.Total)
                .ToList();

            var labels = new List<string>();
            var values = new List<decimal>();

            foreach (var group in groups.Take(6))
            {
                labels.Add(group.Name);
                values.Add(group.Total);
            }

            decimal others = groups.Skip(6).Sum(g => g.Total);
            if (others > 0m)
            {
                labels.Add("Прочие услуги");
                values.Add(others);
            }

            _pieLabels = labels.ToArray();
            _pieValues = values.ToArray();
        }

        /// <summary>Строит рейтинг клиентов по сумме покупок (топ-8).</summary>
        private void BuildTopClients(List<Sale> sales)
        {
            var view = sales
                .GroupBy(s => s.ClientFullName)
                .Select(g => new
                {
                    ClientFullName = g.Key,
                    SalesCount = g.Count(),
                    Total = g.Sum(s => s.FinalPrice)
                })
                .OrderByDescending(g => g.Total)
                .Take(8)
                .Select(g => new
                {
                    g.ClientFullName,
                    g.SalesCount,
                    TotalText = g.Total.ToString("0.00")
                })
                .ToList();

            dgvTopClients.DataSource = null;
            dgvTopClients.DataSource = view;
        }

        // ==================== Отрисовка диаграмм ====================

        /// <summary>Отрисовка столбчатой диаграммы выручки по месяцам.</summary>
        private void pnlBar_Paint(object sender, PaintEventArgs e)
        {
            ChartRenderer.DrawBarChart(
                e.Graphics, pnlBar.ClientRectangle,
                "Выручка по месяцам, руб.",
                _barLabels, _barValues, ChartRenderer.AccentColor);
        }

        /// <summary>Отрисовка круговой диаграммы структуры выручки.</summary>
        private void pnlPie_Paint(object sender, PaintEventArgs e)
        {
            ChartRenderer.DrawPieChart(
                e.Graphics, pnlPie.ClientRectangle,
                "Структура выручки по услугам",
                _pieLabels, _pieValues);
        }

        // ==================== Выгрузка в CSV ====================

        /// <summary>Выгружает помесячную статистику в CSV-файл.</summary>
        private void btnExportCsv_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Title = "Выгрузка статистики в CSV";
                dialog.Filter = "Текст CSV (*.csv)|*.csv";
                dialog.FileName = "statistics.csv";

                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    CsvExporter.Export(dialog.FileName,
                        new[] { "Месяц", "Выручка, руб.", "Расходы, руб.", "Прибыль, руб." },
                        _monthRows);

                    AuditLogger.Log("Выгрузка статистики в CSV", Path.GetFileName(dialog.FileName));
                    SetStatus("Выгружено в файл: " + Path.GetFileName(dialog.FileName));
                }
                catch (PoolDataException ex)
                {
                    ShowError(ex.Message);
                }
            }
        }

        // ==================== Служебные сообщения ====================

        /// <summary>Показывает сообщение об успешной операции в строке состояния.</summary>
        private void SetStatus(string message)
        {
            lblStatus.Text = message;
        }

        /// <summary>Показывает сообщение об ошибке выполнения операции.</summary>
        private void ShowError(string message)
        {
            lblStatus.Text = "Ошибка выполнения операции";
            MessageBox.Show(this, message, "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}

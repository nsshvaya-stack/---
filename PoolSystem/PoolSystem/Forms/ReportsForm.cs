using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;
using PoolSystem.Analytics;
using PoolSystem.Data;
using PoolSystem.Exceptions;
using PoolSystem.Models;

namespace PoolSystem.Forms
{
    /// <summary>
    /// Модуль «Экономические показатели» — реализация индивидуального задания:
    /// расчет выручки, расходов, прибыли, рентабельности, среднего чека,
    /// суммы скидок и самой доходной услуги за выбранный период.
    /// Модуль доступен только администратору.
    /// </summary>
    public partial class ReportsForm : Form
    {
        /// <summary>
        /// Конструктор окна отчетов.
        /// </summary>
        public ReportsForm()
        {
            InitializeComponent();
            dtpStart.Value = DateTime.Today.AddDays(-30);
            dtpEnd.Value = DateTime.Today;
            CalculateReport();
        }

        /// <summary>Обработчик кнопки «Рассчитать».</summary>
        private void btnCalculate_Click(object sender, EventArgs e)
        {
            CalculateReport();
        }

        /// <summary>Рассчитывает экономические показатели за выбранный период.</summary>
        private void CalculateReport()
        {
            DateTime start = dtpStart.Value.Date;
            DateTime end = dtpEnd.Value.Date;

            if (start > end)
            {
                ShowWarning("Дата начала периода не может быть позже даты окончания.");
                return;
            }

            List<Sale> sales = DataQuery.FilterSalesByPeriod(DataManager.Data.Sales, start, end);
            List<Expense> expenses = DataQuery.FilterExpensesByPeriod(DataManager.Data.Expenses, start, end);

            decimal revenue = FinancialCalculator.CalculateRevenue(sales);
            decimal expensesTotal = FinancialCalculator.CalculateExpenses(expenses);
            decimal profit = FinancialCalculator.CalculateProfit(revenue, expensesTotal);
            decimal profitability = FinancialCalculator.CalculateProfitability(profit, expensesTotal);
            int salesCount = FinancialCalculator.CalculateSalesCount(sales);
            decimal averageCheck = FinancialCalculator.CalculateAverageCheck(revenue, salesCount);
            decimal discounts = FinancialCalculator.CalculateTotalDiscounts(sales);
            string topService = FinancialCalculator.FindTopService(sales);

            lblRevenueValue.Text = FormatMoney(revenue) + " руб.";
            lblExpensesValue.Text = FormatMoney(expensesTotal) + " руб.";
            lblProfitValue.Text = FormatMoney(profit) + " руб.";
            lblProfitabilityValue.Text = FormatMoney(profitability) + " %";
            lblSalesCountValue.Text = salesCount.ToString();
            lblAvgCheckValue.Text = FormatMoney(averageCheck) + " руб.";
            lblDiscountsValue.Text = FormatMoney(discounts) + " руб.";
            lblTopServiceValue.Text = topService;

            FillDetailsGrid(sales);

            lblCount.Text = "Период: " + start.ToString("dd.MM.yyyy") + " — " + end.ToString("dd.MM.yyyy");
            SetStatus("Отчет рассчитан.");
        }

        /// <summary>Заполняет таблицу детализации продаж за период.</summary>
        private void FillDetailsGrid(List<Sale> sales)
        {
            List<Sale> ordered = DataQuery.SortSalesByDate(sales);
            var view = new List<object>();

            foreach (Sale sale in ordered)
            {
                view.Add(new
                {
                    DateText = sale.Date.ToString("dd.MM.yyyy HH:mm"),
                    ClientFullName = sale.ClientFullName,
                    ServiceName = sale.ServiceName,
                    FinalPriceText = sale.FinalPrice.ToString("0.00")
                });
            }

            dgvReportDetails.DataSource = null;
            dgvReportDetails.DataSource = view;
        }

        /// <summary>Сохраняет отчет в текстовый файл по запросу пользователя.</summary>
        private void btnExport_Click(object sender, EventArgs e)
        {
            DateTime start = dtpStart.Value.Date;
            DateTime end = dtpEnd.Value.Date;

            if (start > end)
            {
                ShowWarning("Дата начала периода не может быть позже даты окончания.");
                return;
            }

            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Title = "Сохранить отчет";
                dialog.Filter = "Текстовый файл (*.txt)|*.txt|Все файлы (*.*)|*.*";
                dialog.FileName = "economic_report.txt";

                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    string text = TextReportBuilder.BuildEconomicReport(
                        DataManager.Data.Sales,
                        DataManager.Data.Expenses,
                        start,
                        end);

                    File.WriteAllText(dialog.FileName, text, Encoding.UTF8);

                    SetStatus("Отчет сохранен: " + dialog.FileName);
                    MessageBox.Show(this, "Отчет сохранен в файл.", "Сообщение",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (IOException ex)
                {
                    ShowError("Ошибка записи файла: " + ex.Message);
                }
                catch (UnauthorizedAccessException ex)
                {
                    ShowError("Нет прав на запись в файл: " + ex.Message);
                }
            }
        }

        // ==================== Вспомогательные методы ====================

        private static string FormatMoney(decimal value)
        {
            return value.ToString("0.00", CultureInfo.CurrentCulture);
        }

        private void SetStatus(string message)
        {
            lblStatus.Text = message;
        }

        private void ShowWarning(string message)
        {
            lblStatus.Text = "Проверьте введенные данные";
            MessageBox.Show(this, message, "Предупреждение",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void ShowError(string message)
        {
            lblStatus.Text = "Ошибка выполнения операции";
            MessageBox.Show(this, message, "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}

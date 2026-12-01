using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using WinFormsApp1.Data;
using WinFormsApp1.Models;

namespace WinFormsApp1
{
    public partial class ReportForm : Form
    {
        AppData appData = DataManager.Load();

        // ВАЖНО: Конструктор принимает роль (для защиты модулей)
        public ReportForm(string role)
        {
            InitializeComponent();
            
            if (role != "Администратор")
            {
                MessageBox.Show("Доступ запрещен! Этот модуль только для Администратора.", "Ошибка доступа", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                this.Close();
            }
        }

        // Пустой конструктор (на всякий случай)
        public ReportForm()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            // 1. Берем выбранный период
            DateTime start = dtpStart.Value.Date;
            DateTime end = dtpEnd.Value.Date.AddDays(1).AddSeconds(-1);

            // 2. Фильтруем данные за период
            var salesInPeriod = appData.Sales.Where(s => s.Date >= start && s.Date <= end).ToList();
            var expensesInPeriod = appData.Expenses.Where(ex => ex.Date >= start && ex.Date <= end).ToList();

            // 3. Считаем показатели
            double revenue = Report.CalculateRevenue(salesInPeriod, start, end);
            double expenses = Report.CalculateExpenses(expensesInPeriod, start, end);
            double profit = Report.CalculateProfit(revenue, expenses);
            double profitability = Report.CalculateProfitability(profit, expenses);

            int salesCount = salesInPeriod.Count;
            double avgCheck = salesCount > 0 ? revenue / salesCount : 0;

            // 4. Выводим на экран
            lblRevenue.Text = $"Выручка: {revenue:F2} руб.";
            lblExpenses.Text = $"Затраты: {expenses:F2} руб.";
            lblProfit.Text = $"Прибыль: {profit:F2} руб.";
            lblProfitability.Text = $"Рентабельность: {profitability:F2} %";
            lblSalesCount.Text = $"Количество продаж: {salesCount} шт.";
            lblAverageCheck.Text = $"Средний чек: {avgCheck:F2} руб.";

            // 5. Заполняем таблицу детализации
            var details = salesInPeriod.Select(s => new
            {
                Дата = s.Date.ToString("dd.MM.yyyy"),
                Клиент = s.Client.FullName,
                Услуга = s.Service.Name,
                Сумма = s.FinalPrice
            }).ToList();

            dataGridViewReportDetails.DataSource = details;
        }

        private void btnSaveReport_Click(object sender, EventArgs e)
        {
            // Сохранение отчета в текстовый файл на Рабочий стол
            string reportText = $"--- ОТЧЕТ ЗА ПЕРИОД С {dtpStart.Value:dd.MM.yyyy} ПО {dtpEnd.Value:dd.MM.yyyy} ---\n\n" +
                                $"{lblRevenue.Text}\n" +
                                $"{lblExpenses.Text}\n" +
                                $"{lblProfit.Text}\n" +
                                $"{lblProfitability.Text}\n" +
                                $"{lblSalesCount.Text}\n" +
                                $"{lblAverageCheck.Text}\n";

            string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "Report.txt");
            File.WriteAllText(path, reportText);
            MessageBox.Show("Отчет сохранен на Рабочий стол в файл Report.txt!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
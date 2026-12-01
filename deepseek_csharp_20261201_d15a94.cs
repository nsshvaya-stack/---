using System;
using System.Linq;
using System.Windows.Forms;
using WinFormsApp1.Data;
using WinFormsApp1.Models;

namespace WinFormsApp1
{
    public partial class ExpensesForm : Form
    {
        AppData appData = DataManager.Load();

        public ExpensesForm()
        {
            InitializeComponent();
            RefreshGrid();
        }

        private void btnAddExpense_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtExpensePurpose.Text) || !double.TryParse(txtExpenseAmount.Text, out double amount))
            {
                MessageBox.Show("Введите корректное назначение и сумму!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Expense newExpense = new Expense(txtExpensePurpose.Text, amount, DateTime.Now);
            appData.Expenses.Add(newExpense);
            DataManager.Save(appData);

            RefreshGrid();
            txtExpensePurpose.Clear();
            txtExpenseAmount.Clear();
        }

        private void btnDeleteExpense_Click(object sender, EventArgs e)
        {
            if (dataGridViewExpenses.CurrentRow == null) return;
            if (MessageBox.Show("Удалить этот расход?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No) return;

            Expense selected = (Expense)dataGridViewExpenses.CurrentRow.DataBoundItem;
            appData.Expenses.Remove(selected);
            DataManager.Save(appData);
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            dataGridViewExpenses.DataSource = null;
            dataGridViewExpenses.DataSource = appData.Expenses.ToList();
        }
    }
}
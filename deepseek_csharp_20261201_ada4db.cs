using System;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        private string userRole;

        public Form1(string role)
        {
            InitializeComponent();
            userRole = role;
            this.Text = $"Бассейн ПолесГУ - Режим: {role}";
            SetupUIForRole();
        }

        public Form1() { InitializeComponent(); }

        private void SetupUIForRole()
        {
            if (userRole == "Кассир")
            {
                btnExpenses.Visible = false;
                btnReport.Visible = false;
            }
        }

        private void button1_Click(object sender, EventArgs e) { new ClientsForm().ShowDialog(); }
        private void btnServices_Click(object sender, EventArgs e) { new ServicesForm().ShowDialog(); }
        private void btnSales_Click(object sender, EventArgs e) { new SalesForm().ShowDialog(); }
        private void btnExpenses_Click(object sender, EventArgs e) { new ExpensesForm().ShowDialog(); }
        private void btnReport_Click(object sender, EventArgs e) { new ReportForm(userRole).ShowDialog(); }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            new LoginForm().Show();
            this.Close();
        }
    }
}
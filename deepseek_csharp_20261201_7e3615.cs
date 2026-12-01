using System;
using System.Linq;
using System.Windows.Forms;
using WinFormsApp1.Data;
using WinFormsApp1.Models;

namespace WinFormsApp1
{
    public partial class ServicesForm : Form
    {
        AppData appData = DataManager.Load();

        public ServicesForm()
        {
            InitializeComponent();
            RefreshGrid();
        }

        private void btnAddService_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtServiceName.Text) || !double.TryParse(txtServicePrice.Text, out double price))
            {
                MessageBox.Show("Введите название и корректную цену!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Service newService = new Service(txtServiceName.Text, price);
            appData.Services.Add(newService);
            DataManager.Save(appData);

            RefreshGrid();
            txtServiceName.Clear();
            txtServicePrice.Clear();
        }

        private void btnDeleteService_Click(object sender, EventArgs e)
        {
            if (dataGridViewServices.CurrentRow == null) return;
            if (MessageBox.Show("Удалить эту услугу?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No) return;

            Service selected = (Service)dataGridViewServices.CurrentRow.DataBoundItem;
            appData.Services.Remove(selected);
            DataManager.Save(appData);
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            dataGridViewServices.DataSource = null;
            dataGridViewServices.DataSource = appData.Services.ToList();
        }
    }
}
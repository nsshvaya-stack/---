using System;
using System.Linq;
using System.Windows.Forms;
using WinFormsApp1.Data;
using WinFormsApp1.Models;

namespace WinFormsApp1
{
    public partial class SalesForm : Form
    {
        AppData appData = DataManager.Load();

        public SalesForm()
        {
            InitializeComponent();
            LoadComboBoxes();
            RefreshGrid();
        }

        private void LoadComboBoxes()
        {
            cmbSaleClient.DataSource = null;
            cmbSaleClient.DataSource = appData.Clients;
            cmbSaleClient.DisplayMember = "FullName";

            cmbSaleService.DataSource = null;
            cmbSaleService.DataSource = appData.Services;
            cmbSaleService.DisplayMember = "Name";
        }

        private void btnSell_Click(object sender, EventArgs e)
        {
            if (cmbSaleClient.SelectedIndex == -1) cmbSaleClient.SelectedIndex = 0;
            if (cmbSaleService.SelectedIndex == -1) cmbSaleService.SelectedIndex = 0;

            if (cmbSaleClient.SelectedItem == null || cmbSaleService.SelectedItem == null) return;

            Client selectedClient = (Client)cmbSaleClient.SelectedItem;
            Service selectedService = (Service)cmbSaleService.SelectedItem;

            Sale newSale = new Sale(selectedClient, selectedService, DateTime.Now);
            appData.Sales.Add(newSale);
            DataManager.Save(appData);
            RefreshGrid();

            MessageBox.Show($"Оформлено! Сумма: {newSale.FinalPrice} руб.");
        }

        private void btnDeleteSale_Click(object sender, EventArgs e)
        {
            if (dataGridViewSales.CurrentRow == null) return;
            if (MessageBox.Show("Отменить продажу?", "Вопрос", MessageBoxButtons.YesNo) == DialogResult.No) return;

            int index = dataGridViewSales.CurrentRow.Index;
            appData.Sales.RemoveAt(index);
            DataManager.Save(appData);
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            dataGridViewSales.DataSource = null;
            var displayList = appData.Sales.Select(s => new
            {
                Дата = s.Date.ToString("dd.MM.yyyy HH:mm"),
                Клиент = s.Client.FullName,
                Услуга = s.Service.Name,
                Сумма = s.FinalPrice
            }).ToList();
            dataGridViewSales.DataSource = displayList;
        }
    }
}
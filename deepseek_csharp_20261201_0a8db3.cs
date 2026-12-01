using System;
using System.Linq;
using System.Windows.Forms;
using WinFormsApp1.Data;
using WinFormsApp1.Models;

namespace WinFormsApp1
{
    public partial class ClientsForm : Form
    {
        AppData appData = DataManager.Load();

        public ClientsForm()
        {
            InitializeComponent();
            RefreshGrid();
        }

        private void btnAddClient_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtClientName.Text) || cmbClientType.SelectedIndex == -1) return;

            string name = txtClientName.Text;
            string category = cmbClientType.SelectedItem.ToString();

            Client newClient;
            if (category == "Студент ПолесГУ") newClient = new StudentClient(name);
            else if (category == "Сотрудник ПолесГУ") newClient = new StaffClient(name);
            else newClient = new ExternalClient(name);

            appData.Clients.Add(newClient);
            DataManager.Save(appData);
            RefreshGrid();
            txtClientName.Clear();
        }

        private void btnDeleteClient_Click(object sender, EventArgs e)
        {
            if (dataGridViewClients.CurrentRow == null) return;
            if (MessageBox.Show("Удалить?", "Вопрос", MessageBoxButtons.YesNo) == DialogResult.No) return;

            Client selected = (Client)dataGridViewClients.CurrentRow.DataBoundItem;
            appData.Clients.Remove(selected);
            DataManager.Save(appData);
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            dataGridViewClients.DataSource = null;
            dataGridViewClients.DataSource = appData.Clients.ToList();
        }
    }
}
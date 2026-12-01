using System;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            cmbRole.SelectedIndex = 0; 
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string role = cmbRole.SelectedItem.ToString();
            Form1 mainForm = new Form1(role); // Передаем роль в меню
            mainForm.Show();
            this.Hide();
        }
    }
}
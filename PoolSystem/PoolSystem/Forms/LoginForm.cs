using System;
using System.Windows.Forms;

namespace PoolSystem.Forms
{
    /// <summary>
    /// Окно входа в систему: пользователь выбирает роль,
    /// под которой будут доступны функции приложения.
    /// </summary>
    public partial class LoginForm : Form
    {
        private MainForm _mainForm;

        /// <summary>
        /// Конструктор окна входа.
        /// </summary>
        public LoginForm()
        {
            InitializeComponent();
            cmbRole.SelectedIndex = 0;
        }

        /// <summary>
        /// Обработчик кнопки «Войти»: открывает главное окно
        /// и скрывает окно входа.
        /// </summary>
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string role = cmbRole.SelectedItem.ToString();

            _mainForm = new MainForm(role);
            _mainForm.FormClosed += MainForm_FormClosed;
            _mainForm.Show();

            Hide();
        }

        /// <summary>
        /// При закрытии главного окна пользователь возвращается к окну входа
        /// (смена роли без завершения приложения).
        /// </summary>
        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Show();
        }
    }
}

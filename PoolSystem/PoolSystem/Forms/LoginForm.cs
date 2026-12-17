using System;
using System.Collections.Generic;
using System.Windows.Forms;
using PoolSystem.Data;

namespace PoolSystem.Forms
{
    /// <summary>
    /// Окно входа в систему: пользователь вводит логин и пароль.
    /// Роль пользователя (администратор или кассир) определяется
    /// учётной записью, под которой выполнен вход.
    /// </summary>
    public partial class LoginForm : Form
    {
        /// <summary>
        /// Учётная запись пользователя: пароль и роль в системе
        /// (инкапсуляция: данные скрыты в собственном классе).
        /// </summary>
        private class UserAccount
        {
            public UserAccount(string password, string role)
            {
                Password = password;
                Role = role;
            }

            public string Password { get; private set; }
            public string Role { get; private set; }
        }

        /// <summary>
        /// Учётные записи системы (для учебного проекта заданы в коде).
        /// Ключ словаря — логин, значение — пароль и роль пользователя.
        /// </summary>
        private static readonly Dictionary<string, UserAccount> Accounts =
            new Dictionary<string, UserAccount>(StringComparer.OrdinalIgnoreCase)
        {
            { "admin", new UserAccount("admin", "Администратор") },
            { "cashier", new UserAccount("cashier", "Кассир") }
        };

        private MainForm _mainForm;

        /// <summary>
        /// Конструктор окна входа.
        /// </summary>
        public LoginForm()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Обработчик кнопки «Войти»: проверяет логин и пароль.
        /// При успехе открывается главное окно, при ошибке выводится сообщение.
        /// </summary>
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            UserAccount account;

            bool valid = Accounts.TryGetValue(login, out account)
                         && account.Password == txtPassword.Text;

            if (!valid)
            {
                lblError.Text = "Неверный логин или пароль.\r\nПроверьте раскладку клавиатуры.";
                lblError.Visible = true;
                AuditLogger.Log("Неудачная попытка входа",
                    string.IsNullOrEmpty(login) ? "(логин не указан)" : "логин: " + login);
                txtPassword.Clear();
                txtPassword.Focus();
                return;
            }

            lblError.Visible = false;
            AuditLogger.Log("Вход в систему",
                "пользователь: " + login + ", роль: " + account.Role);

            _mainForm = new MainForm(account.Role);
            _mainForm.FormClosed += MainForm_FormClosed;
            _mainForm.Show();

            Hide();
        }

        /// <summary>
        /// При закрытии главного окна пользователь возвращается к окну входа
        /// (смена учётной записи без завершения приложения). Пароль очищается.
        /// </summary>
        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            txtPassword.Clear();
            lblError.Visible = false;
            Show();
            txtPassword.Focus();
        }
    }
}

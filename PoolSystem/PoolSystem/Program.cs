using System;
using System.Windows.Forms;
using PoolSystem.Data;
using PoolSystem.Forms;

namespace PoolSystem
{
    /// <summary>
    /// Точка входа в приложение. Отвечает за Initialization приложения,
    /// загрузку (или создание) файла данных и запуск окна входа в систему.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>
        [STAThread]
        private static void Main()
        {
            // Стандартная инициализация средств Windows Forms
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.SetHighDpiMode(HighDpiMode.SystemAware);

            // Загрузка данных из файла; при неудаче — резервные демонстрационные данные
            try
            {
                DataManager.Initialize();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось загрузить файл данных:\n" + ex.Message +
                    "\n\nБудут использованы демонстрационные данные.",
                    "Ошибка загрузки данных",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                DataManager.ResetToDemoData();
            }

            // Приложением управление начинается с окна выбора роли пользователя
            Application.Run(new LoginForm());
        }
    }
}

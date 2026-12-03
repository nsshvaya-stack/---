using System;
using System.Windows.Forms;
using PoolSystem.Data;
using PoolSystem.Forms;

namespace PoolSystem
{
    /// <summary>
    /// Точка входа в приложение. Отвечает за инициализацию приложения,
    /// загрузку (или создание) файлов данных, ведение журнала действий,
    /// резервное копирование при выходе и запуск окна входа в систему.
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

            // Инициализация дополнительных хранилищ (абонементы, расписание секций);
            // при неудаче — демонстрационные наборы данных
            try
            {
                SubscriptionStore.Initialize();
                ScheduleStore.Initialize();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось загрузить дополнительные данные:\n" + ex.Message +
                    "\n\nБудут использованы демонстрационные данные.",
                    "Ошибка загрузки данных",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                SubscriptionStore.ResetToDemo();
                ScheduleStore.ResetToDemo();
            }

            AuditLogger.Log("Приложение запущено");

            // Резервное копирование данных при завершении работы приложения
            Application.ApplicationExit += delegate
            {
                try
                {
                    BackupManager.CreateBackup("при выходе");
                }
                catch (Exception)
                {
                    // ошибка копирования не должна мешать завершению работы
                }
                AuditLogger.Log("Приложение завершено");
            };

            // Приложением управление начинается с окна выбора роли пользователя
            Application.Run(new LoginForm());
        }
    }
}

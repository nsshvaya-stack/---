using System;
using System.IO;
using System.Text;

namespace PoolSystem.Data
{
    /// <summary>
    /// Класс «Журнал действий» — простейший журнал аудита: каждая значимая
    /// операция пользователя (оформление карточки, отметка посещения, запись
    /// в секцию, удаление, резервное копирование) дописывается в текстовый
    /// файл system_log.txt с датой, временем и пользователем (ролью).
    /// Ошибки записи в журнал не прерывают работу приложения.
    /// </summary>
    public static class AuditLogger
    {
        /// <summary>Имя файла журнала действий.</summary>
        public const string LogFileName = "system_log.txt";

        private static readonly object SyncRoot = new object();

        /// <summary>Текущий пользователь (роль), указывается главным окном.</summary>
        public static string CurrentUser { get; set; }

        static AuditLogger()
        {
            CurrentUser = "Система";
        }

        /// <summary>Полный путь файла журнала.</summary>
        public static string LogPath
        {
            get { return Path.Combine(AppContext.BaseDirectory, LogFileName); }
        }

        /// <summary>
        /// Записывает строку журнала. Повреждение или блокировка файла
        /// журнала не должны влиять на работу с данными, поэтому ошибки
        /// ввода-вывода намеренно игнорируются.
        /// </summary>
        /// <param name="action">Совершенное действие.</param>
        /// <param name="details">Детали действия (клиент, сумма, номер записи).</param>
        public static void Log(string action, string details = "")
        {
            try
            {
                string line = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss") +
                              " | " + CurrentUser +
                              " | " + action +
                              (string.IsNullOrWhiteSpace(details) ? string.Empty : " — " + details);

                lock (SyncRoot)
                {
                    File.AppendAllText(LogPath, line + Environment.NewLine, Encoding.UTF8);
                }
            }
            catch (IOException)
            {
                // журнал — вспомогательная подсистема: ошибки записи не мешают основной работе
            }
            catch (UnauthorizedAccessException)
            {
                // файл журнала может быть занят другим процессом — пропускаем запись
            }
        }
    }
}

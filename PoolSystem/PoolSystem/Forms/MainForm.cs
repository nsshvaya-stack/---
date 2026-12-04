using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using PoolSystem.Data;
using PoolSystem.Exceptions;

namespace PoolSystem.Forms
{
    /// <summary>
    /// Главное окно приложения: меню навигации, кнопки быстрого доступа,
    /// информация о роли пользователя и состоянии файла данных.
    /// </summary>
    public partial class MainForm : Form
    {
        private const string AdminRole = "Администратор";

        private readonly string _role;

        /// <summary>
        /// Конструктор главного окна.
        /// </summary>
        /// <param name="role">Роль пользователя («Администратор» или «Кассир»).</param>
        public MainForm(string role)
        {
            InitializeComponent();
            _role = role;
            AuditLogger.CurrentUser = _role;
            AuditLogger.Log("Вход в систему", "роль: " + _role);
            SetupUIForRole();
            SetupTileHover();
            RefreshFileStatus();
        }

        // ==================== Оформление плиток модулей ====================

        /// <summary>Цвета акцентной темы (бирюзовая палитра).</summary>
        private static readonly Color TileBackColor = Color.FromArgb(238, 249, 246);
        private static readonly Color TileForeColor = Color.FromArgb(15, 118, 110);
        private static readonly Color TileHoverColor = Color.FromArgb(15, 118, 110);

        /// <summary>
        /// Подключает подсветку плиток модулей при наведении указателя мыши:
        /// плитка окрашивается в акцентный цвет, текст становится белым.
        /// </summary>
        private void SetupTileHover()
        {
            Button[] tiles =
            {
                btnClients, btnServices, btnSales, btnExpenses,
                btnReports, btnSubscriptions, btnSchedule, btnStatistics
            };
            foreach (Button tile in tiles)
            {
                tile.MouseEnter += Tile_MouseEnter;
                tile.MouseLeave += Tile_MouseLeave;
            }
        }

        private void Tile_MouseEnter(object sender, EventArgs e)
        {
            Button tile = (Button)sender;
            tile.BackColor = TileHoverColor;
            tile.ForeColor = Color.White;
        }

        private void Tile_MouseLeave(object sender, EventArgs e)
        {
            Button tile = (Button)sender;
            tile.BackColor = TileBackColor;
            tile.ForeColor = TileForeColor;
        }

        // ==================== Настройка интерфейса по роли ====================

        /// <summary>
        /// Скрывает модули, недоступные текущей роли (разграничение прав доступа).
        /// </summary>
        private void SetupUIForRole()
        {
            lblRoleInfo.Text = "Роль: " + _role;
            lblStatus.Text = "Добро пожаловать, " + _role + "!";

            if (_role != AdminRole)
            {
                mnuExpenses.Visible = false;
                mnuReports.Visible = false;
                btnExpenses.Visible = false;
                btnReports.Visible = false;
                mnuStatistics.Visible = false;
                btnStatistics.Visible = false;
                mnuFileBackup.Visible = false;
                mnuFileRestore.Visible = false;
            }
        }

        /// <summary>
        /// Отображает сведения о текущем файле данных в строке состояния.
        /// </summary>
        private void RefreshFileStatus()
        {
            lblFileStatus.Text = string.IsNullOrEmpty(DataManager.CurrentPath)
                ? "Файл данных: не выбран"
                : "Файл данных: " + Path.GetFileName(DataManager.CurrentPath);
        }

        // ==================== Операции с файлом данных ====================

        /// <summary>Создание нового пустого файла данных.</summary>
        private void mnuFileNew_Click(object sender, EventArgs e)
        {
            if (IsDataFileExists() && !Confirm("Текущий файл данных будет перезаписан пустым файлом. Продолжить?"))
            {
                return;
            }

            try
            {
                DataManager.CreateNewFile();
                RefreshFileStatus();
                ShowInfo("Создан новый пустой файл данных.");
            }
            catch (PoolDataException ex)
            {
                ShowError(ex.Message);
            }
        }

        /// <summary>Открытие существующего файла данных.</summary>
        private void mnuFileOpen_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "Открыть файл данных";
                dialog.Filter = "Файлы данных бассейна (*.json)|*.json|Все файлы (*.*)|*.*";

                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    DataManager.Load(dialog.FileName);
                    RefreshFileStatus();
                    ShowInfo("Файл данных успешно загружен.");
                }
                catch (PoolDataException ex)
                {
                    ShowError(ex.Message);
                }
            }
        }

        /// <summary>Сохранение данных в текущий файл.</summary>
        private void mnuFileSave_Click(object sender, EventArgs e)
        {
            try
            {
                DataManager.Save();
                RefreshFileStatus();
                ShowInfo("Данные сохранены в файл.");
            }
            catch (PoolDataException ex)
            {
                ShowError(ex.Message);
            }
        }

        /// <summary>Удаление файла данных (с подтверждением).</summary>
        private void mnuFileDelete_Click(object sender, EventArgs e)
        {
            if (!Confirm("Вы действительно хотите удалить файл данных?"))
            {
                return;
            }

            try
            {
                DataManager.DeleteFile();
                RefreshFileStatus();
                ShowInfo("Файл данных удалён.");
            }
            catch (PoolDataException ex)
            {
                ShowError(ex.Message);
            }
        }

        /// <summary>Смена пользователя: возврат к окну входа.</summary>
        private void mnuFileSwitchUser_Click(object sender, EventArgs e)
        {
            Close();
        }

        /// <summary>Выход из приложения.</summary>
        private void mnuFileExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // ==================== Окна модулей ====================

        /// <summary>Открывает модальное окно модуля и обновляет статус.</summary>
        private void OpenModule(Form moduleForm)
        {
            moduleForm.ShowDialog(this);
            RefreshFileStatus();
        }

        private void mnuClients_Click(object sender, EventArgs e)
        {
            OpenModule(new ClientsForm());
        }

        private void btnClients_Click(object sender, EventArgs e)
        {
            OpenModule(new ClientsForm());
        }

        private void mnuServices_Click(object sender, EventArgs e)
        {
            OpenModule(new ServicesForm());
        }

        private void btnServices_Click(object sender, EventArgs e)
        {
            OpenModule(new ServicesForm());
        }

        private void mnuSales_Click(object sender, EventArgs e)
        {
            OpenModule(new SalesForm());
        }

        private void btnSales_Click(object sender, EventArgs e)
        {
            OpenModule(new SalesForm());
        }

        private void mnuExpenses_Click(object sender, EventArgs e)
        {
            OpenModule(new ExpensesForm());
        }

        private void btnExpenses_Click(object sender, EventArgs e)
        {
            OpenModule(new ExpensesForm());
        }

        private void mnuEconomic_Click(object sender, EventArgs e)
        {
            OpenModule(new ReportsForm());
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            OpenModule(new ReportsForm());
        }

        private void mnuSubscriptions_Click(object sender, EventArgs e)
        {
            OpenModule(new SubscriptionCardsForm());
        }

        private void btnSubscriptions_Click(object sender, EventArgs e)
        {
            OpenModule(new SubscriptionCardsForm());
        }

        private void mnuSchedule_Click(object sender, EventArgs e)
        {
            OpenModule(new ScheduleForm());
        }

        private void btnSchedule_Click(object sender, EventArgs e)
        {
            OpenModule(new ScheduleForm());
        }

        private void mnuStatistics_Click(object sender, EventArgs e)
        {
            OpenModule(new StatisticsForm());
        }

        private void btnStatistics_Click(object sender, EventArgs e)
        {
            OpenModule(new StatisticsForm());
        }

        // ==================== Резервное копирование ====================

        /// <summary>Создание резервной копии всех файлов данных.</summary>
        private void mnuFileBackup_Click(object sender, EventArgs e)
        {
            try
            {
                string folder = BackupManager.CreateBackup("вручную");
                AuditLogger.Log("Создана резервная копия данных", Path.GetFileName(folder));

                ShowInfo("Резервная копия создана:\n" + folder);
            }
            catch (PoolDataException ex)
            {
                ShowError(ex.Message);
            }
        }

        /// <summary>Восстановление данных из выбранной резервной копии.</summary>
        private void mnuFileRestore_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog dialog = new FolderBrowserDialog())
            {
                dialog.Description = "Выберите папку резервной копии (папки копий хранятся в каталоге «backups» рядом с программой)";

                if (Directory.Exists(BackupManager.BackupsFolder))
                {
                    dialog.SelectedPath = BackupManager.BackupsFolder;
                }

                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                if (!Confirm("Восстановить данные из выбранной копии? Текущие файлы данных будут перезаписаны."))
                {
                    return;
                }

                try
                {
                    BackupManager.Restore(dialog.SelectedPath);
                    AuditLogger.Log("Восстановление данных из резервной копии", dialog.SelectedPath);

                    // Перезагрузка данных из восстановленных файлов
                    string restoredPath = Path.Combine(AppContext.BaseDirectory, DataManager.DefaultFileName);
                    if (File.Exists(restoredPath))
                    {
                        DataManager.Load(restoredPath);
                    }
                    SubscriptionStore.Initialize();
                    ScheduleStore.Initialize();

                    RefreshFileStatus();
                    ShowInfo("Данные восстановлены из резервной копии.");
                }
                catch (PoolDataException ex)
                {
                    ShowError(ex.Message);
                }
            }
        }

        /// <summary>Справка «О программе».</summary>
        private void mnuAbout_Click(object sender, EventArgs e)
        {
            MessageBox.Show(this,
                "Автоматизированная система «Бассейн ПолесГУ»\n" +
                "Объектно-ориентированное программное средство расчёта экономических показателей.\n\n" +
                "Модули: справочники, продажи, расходы, абонементы,\n" +
                "расписание секций, статистика и диаграммы, резервное копирование.\n\n" +
                "Учебный курсовой проект по дисциплине\n" +
                "«Объектно-ориентированное проектирование и программирование».\n" +
                "Язык программирования: C# (.NET 8).\n" +
                "Среда разработки: Microsoft Visual Studio.",
                "О программе",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // ==================== Вспомогательные методы ====================

        /// <summary>Проверяет, существует ли текущий файл данных на диске.</summary>
        private bool IsDataFileExists()
        {
            return !string.IsNullOrEmpty(DataManager.CurrentPath)
                   && File.Exists(DataManager.CurrentPath);
        }

        /// <summary>Запрашивает подтверждение необратимого действия.</summary>
        private bool Confirm(string message)
        {
            return MessageBox.Show(this, message, "Подтверждение действия",
                       MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        /// <summary>Сообщает пользователю об успешной операции.</summary>
        private void ShowInfo(string message)
        {
            lblStatus.Text = message;
            MessageBox.Show(this, message, "Сообщение",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>Сообщает пользователю об ошибке операции.</summary>
        private void ShowError(string message)
        {
            lblStatus.Text = "Ошибка выполнения операции";
            MessageBox.Show(this, message, "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}

namespace PoolSystem.Forms
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, созданный редактором форм Windows

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mnuFile;
        private System.Windows.Forms.ToolStripMenuItem mnuFileNew;
        private System.Windows.Forms.ToolStripMenuItem mnuFileOpen;
        private System.Windows.Forms.ToolStripMenuItem mnuFileSave;
        private System.Windows.Forms.ToolStripMenuItem mnuFileDelete;
        private System.Windows.Forms.ToolStripMenuItem mnuFileBackup;
        private System.Windows.Forms.ToolStripMenuItem mnuFileRestore;
        private System.Windows.Forms.ToolStripSeparator mnuFileSeparator;
        private System.Windows.Forms.ToolStripMenuItem mnuFileSwitchUser;
        private System.Windows.Forms.ToolStripMenuItem mnuFileExit;
        private System.Windows.Forms.ToolStripMenuItem mnuCatalogs;
        private System.Windows.Forms.ToolStripMenuItem mnuClients;
        private System.Windows.Forms.ToolStripMenuItem mnuServices;
        private System.Windows.Forms.ToolStripMenuItem mnuOperations;
        private System.Windows.Forms.ToolStripMenuItem mnuSales;
        private System.Windows.Forms.ToolStripMenuItem mnuExpenses;
        private System.Windows.Forms.ToolStripMenuItem mnuSubscriptions;
        private System.Windows.Forms.ToolStripMenuItem mnuSchedule;
        private System.Windows.Forms.ToolStripMenuItem mnuReports;
        private System.Windows.Forms.ToolStripMenuItem mnuEconomic;
        private System.Windows.Forms.ToolStripMenuItem mnuStatistics;
        private System.Windows.Forms.ToolStripMenuItem mnuHelp;
        private System.Windows.Forms.ToolStripMenuItem mnuAbout;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblAppTitle;
        private System.Windows.Forms.Label lblAppSubtitle;
        private System.Windows.Forms.FlowLayoutPanel flowMain;
        private System.Windows.Forms.Button btnClients;
        private System.Windows.Forms.Button btnServices;
        private System.Windows.Forms.Button btnSales;
        private System.Windows.Forms.Button btnExpenses;
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.Button btnSubscriptions;
        private System.Windows.Forms.Button btnSchedule;
        private System.Windows.Forms.Button btnStatistics;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;
        private System.Windows.Forms.ToolStripStatusLabel lblRoleInfo;
        private System.Windows.Forms.ToolStripStatusLabel lblFileStatus;

        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.mnuFile = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFileNew = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFileOpen = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFileSave = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFileDelete = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFileBackup = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFileRestore = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFileSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.mnuFileSwitchUser = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFileExit = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCatalogs = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuClients = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuServices = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuOperations = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSales = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuExpenses = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSubscriptions = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSchedule = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuReports = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEconomic = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuStatistics = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuHelp = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAbout = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblAppTitle = new System.Windows.Forms.Label();
            this.lblAppSubtitle = new System.Windows.Forms.Label();
            this.flowMain = new System.Windows.Forms.FlowLayoutPanel();
            this.btnClients = new System.Windows.Forms.Button();
            this.btnServices = new System.Windows.Forms.Button();
            this.btnSales = new System.Windows.Forms.Button();
            this.btnExpenses = new System.Windows.Forms.Button();
            this.btnReports = new System.Windows.Forms.Button();
            this.btnSubscriptions = new System.Windows.Forms.Button();
            this.btnSchedule = new System.Windows.Forms.Button();
            this.btnStatistics = new System.Windows.Forms.Button();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblRoleInfo = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblFileStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.menuStrip1.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.flowMain.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuFile,
            this.mnuCatalogs,
            this.mnuOperations,
            this.mnuReports,
            this.mnuHelp});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(960, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // mnuFile
            // 
            this.mnuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuFileNew,
            this.mnuFileOpen,
            this.mnuFileSave,
            this.mnuFileDelete,
            this.mnuFileBackup,
            this.mnuFileRestore,
            this.mnuFileSeparator,
            this.mnuFileSwitchUser,
            this.mnuFileExit});
            this.mnuFile.Name = "mnuFile";
            this.mnuFile.Size = new System.Drawing.Size(48, 20);
            this.mnuFile.Text = "Файл";
            // 
            // mnuFileNew
            // 
            this.mnuFileNew.Name = "mnuFileNew";
            this.mnuFileNew.Size = new System.Drawing.Size(224, 22);
            this.mnuFileNew.Text = "Создать файл данных...";
            this.mnuFileNew.Click += new System.EventHandler(this.mnuFileNew_Click);
            // 
            // mnuFileOpen
            // 
            this.mnuFileOpen.Name = "mnuFileOpen";
            this.mnuFileOpen.Size = new System.Drawing.Size(224, 22);
            this.mnuFileOpen.Text = "Открыть файл данных...";
            this.mnuFileOpen.Click += new System.EventHandler(this.mnuFileOpen_Click);
            // 
            // mnuFileSave
            // 
            this.mnuFileSave.Name = "mnuFileSave";
            this.mnuFileSave.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S;
            this.mnuFileSave.Size = new System.Drawing.Size(224, 22);
            this.mnuFileSave.Text = "Сохранить данные";
            this.mnuFileSave.Click += new System.EventHandler(this.mnuFileSave_Click);
            // 
            // mnuFileDelete
            // 
            this.mnuFileDelete.Name = "mnuFileDelete";
            this.mnuFileDelete.Size = new System.Drawing.Size(224, 22);
            this.mnuFileDelete.Text = "Удалить файл данных...";
            this.mnuFileDelete.Click += new System.EventHandler(this.mnuFileDelete_Click);
            // 
            // mnuFileBackup
            // 
            this.mnuFileBackup.Name = "mnuFileBackup";
            this.mnuFileBackup.Size = new System.Drawing.Size(224, 22);
            this.mnuFileBackup.Text = "Создать резервную копию...";
            this.mnuFileBackup.Click += new System.EventHandler(this.mnuFileBackup_Click);
            // 
            // mnuFileRestore
            // 
            this.mnuFileRestore.Name = "mnuFileRestore";
            this.mnuFileRestore.Size = new System.Drawing.Size(224, 22);
            this.mnuFileRestore.Text = "Восстановить из копии...";
            this.mnuFileRestore.Click += new System.EventHandler(this.mnuFileRestore_Click);
            // 
            // mnuFileSeparator
            // 
            this.mnuFileSeparator.Name = "mnuFileSeparator";
            this.mnuFileSeparator.Size = new System.Drawing.Size(221, 6);
            // 
            // mnuFileSwitchUser
            // 
            this.mnuFileSwitchUser.Name = "mnuFileSwitchUser";
            this.mnuFileSwitchUser.Size = new System.Drawing.Size(224, 22);
            this.mnuFileSwitchUser.Text = "Сменить пользователя";
            this.mnuFileSwitchUser.Click += new System.EventHandler(this.mnuFileSwitchUser_Click);
            // 
            // mnuFileExit
            // 
            this.mnuFileExit.Name = "mnuFileExit";
            this.mnuFileExit.Size = new System.Drawing.Size(224, 22);
            this.mnuFileExit.Text = "Выход";
            this.mnuFileExit.Click += new System.EventHandler(this.mnuFileExit_Click);
            // 
            // mnuCatalogs
            // 
            this.mnuCatalogs.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuClients,
            this.mnuServices});
            this.mnuCatalogs.Name = "mnuCatalogs";
            this.mnuCatalogs.Size = new System.Drawing.Size(92, 20);
            this.mnuCatalogs.Text = "Справочники";
            // 
            // mnuClients
            // 
            this.mnuClients.Name = "mnuClients";
            this.mnuClients.Size = new System.Drawing.Size(135, 22);
            this.mnuClients.Text = "Клиенты...";
            this.mnuClients.Click += new System.EventHandler(this.mnuClients_Click);
            // 
            // mnuServices
            // 
            this.mnuServices.Name = "mnuServices";
            this.mnuServices.Size = new System.Drawing.Size(135, 22);
            this.mnuServices.Text = "Услуги...";
            this.mnuServices.Click += new System.EventHandler(this.mnuServices_Click);
            // 
            // mnuOperations
            // 
            this.mnuOperations.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuSales,
            this.mnuExpenses,
            this.mnuSubscriptions,
            this.mnuSchedule});
            this.mnuOperations.Name = "mnuOperations";
            this.mnuOperations.Size = new System.Drawing.Size(81, 20);
            this.mnuOperations.Text = "Операции";
            // 
            // mnuSales
            // 
            this.mnuSales.Name = "mnuSales";
            this.mnuSales.Size = new System.Drawing.Size(135, 22);
            this.mnuSales.Text = "Продажи...";
            this.mnuSales.Click += new System.EventHandler(this.mnuSales_Click);
            // 
            // mnuExpenses
            // 
            this.mnuExpenses.Name = "mnuExpenses";
            this.mnuExpenses.Size = new System.Drawing.Size(135, 22);
            this.mnuExpenses.Text = "Расходы...";
            this.mnuExpenses.Click += new System.EventHandler(this.mnuExpenses_Click);
            // 
            // mnuSubscriptions
            // 
            this.mnuSubscriptions.Name = "mnuSubscriptions";
            this.mnuSubscriptions.Size = new System.Drawing.Size(135, 22);
            this.mnuSubscriptions.Text = "Абонементы...";
            this.mnuSubscriptions.Click += new System.EventHandler(this.mnuSubscriptions_Click);
            // 
            // mnuSchedule
            // 
            this.mnuSchedule.Name = "mnuSchedule";
            this.mnuSchedule.Size = new System.Drawing.Size(135, 22);
            this.mnuSchedule.Text = "Расписание секций...";
            this.mnuSchedule.Click += new System.EventHandler(this.mnuSchedule_Click);
            // 
            // mnuReports
            // 
            this.mnuReports.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuEconomic,
            this.mnuStatistics});
            this.mnuReports.Name = "mnuReports";
            this.mnuReports.Size = new System.Drawing.Size(58, 20);
            this.mnuReports.Text = "Отчёты";
            // 
            // mnuEconomic
            // 
            this.mnuEconomic.Name = "mnuEconomic";
            this.mnuEconomic.Size = new System.Drawing.Size(245, 22);
            this.mnuEconomic.Text = "Экономические показатели...";
            this.mnuEconomic.Click += new System.EventHandler(this.mnuEconomic_Click);
            // 
            // mnuStatistics
            // 
            this.mnuStatistics.Name = "mnuStatistics";
            this.mnuStatistics.Size = new System.Drawing.Size(245, 22);
            this.mnuStatistics.Text = "Статистика и диаграммы...";
            this.mnuStatistics.Click += new System.EventHandler(this.mnuStatistics_Click);
            // 
            // mnuHelp
            // 
            this.mnuHelp.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuAbout});
            this.mnuHelp.Name = "mnuHelp";
            this.mnuHelp.Size = new System.Drawing.Size(61, 20);
            this.mnuHelp.Text = "Справка";
            // 
            // mnuAbout
            // 
            this.mnuAbout.Name = "mnuAbout";
            this.mnuAbout.Size = new System.Drawing.Size(152, 22);
            this.mnuAbout.Text = "О программе";
            this.mnuAbout.Click += new System.EventHandler(this.mnuAbout_Click);
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.pnlHeader.Controls.Add(this.lblAppTitle);
            this.pnlHeader.Controls.Add(this.lblAppSubtitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 24);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(960, 92);
            this.pnlHeader.TabIndex = 1;
            // 
            // lblAppTitle
            // 
            this.lblAppTitle.AutoSize = true;
            this.lblAppTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblAppTitle.ForeColor = System.Drawing.Color.White;
            this.lblAppTitle.Location = new System.Drawing.Point(28, 14);
            this.lblAppTitle.Name = "lblAppTitle";
            this.lblAppTitle.Size = new System.Drawing.Size(283, 37);
            this.lblAppTitle.TabIndex = 0;
            this.lblAppTitle.Text = "БАССЕЙН ПОЛЕСГУ";
            // 
            // lblAppSubtitle
            // 
            this.lblAppSubtitle.AutoSize = true;
            this.lblAppSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblAppSubtitle.ForeColor = System.Drawing.Color.FromArgb(153, 236, 224);
            this.lblAppSubtitle.Location = new System.Drawing.Point(31, 56);
            this.lblAppSubtitle.Name = "lblAppSubtitle";
            this.lblAppSubtitle.Size = new System.Drawing.Size(443, 17);
            this.lblAppSubtitle.TabIndex = 1;
            this.lblAppSubtitle.Text = "автоматизированная система учёта • расчёт экономических показателей";
            // 
            // flowMain
            // 
            this.flowMain.BackColor = System.Drawing.Color.White;
            this.flowMain.Controls.Add(this.btnClients);
            this.flowMain.Controls.Add(this.btnServices);
            this.flowMain.Controls.Add(this.btnSales);
            this.flowMain.Controls.Add(this.btnExpenses);
            this.flowMain.Controls.Add(this.btnReports);
            this.flowMain.Controls.Add(this.btnSubscriptions);
            this.flowMain.Controls.Add(this.btnSchedule);
            this.flowMain.Controls.Add(this.btnStatistics);
            this.flowMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowMain.Location = new System.Drawing.Point(0, 116);
            this.flowMain.Name = "flowMain";
            this.flowMain.Padding = new System.Windows.Forms.Padding(24);
            this.flowMain.Size = new System.Drawing.Size(960, 481);
            this.flowMain.TabIndex = 2;
            // 
            // btnClients
            // 
            this.btnClients.BackColor = System.Drawing.Color.FromArgb(238, 249, 246);
            this.btnClients.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClients.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(175, 219, 212);
            this.btnClients.FlatAppearance.BorderSize = 1;
            this.btnClients.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClients.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.btnClients.ForeColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.btnClients.Location = new System.Drawing.Point(27, 27);
            this.btnClients.Margin = new System.Windows.Forms.Padding(24, 24, 12, 12);
            this.btnClients.Name = "btnClients";
            this.btnClients.Size = new System.Drawing.Size(216, 88);
            this.btnClients.TabIndex = 0;
            this.btnClients.Text = "Клиенты\r\nсправочник посетителей";
            this.btnClients.UseVisualStyleBackColor = false;
            this.btnClients.Click += new System.EventHandler(this.btnClients_Click);
            // 
            // btnServices
            // 
            this.btnServices.BackColor = System.Drawing.Color.FromArgb(238, 249, 246);
            this.btnServices.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnServices.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(175, 219, 212);
            this.btnServices.FlatAppearance.BorderSize = 1;
            this.btnServices.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnServices.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.btnServices.ForeColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.btnServices.Location = new System.Drawing.Point(279, 27);
            this.btnServices.Margin = new System.Windows.Forms.Padding(24, 24, 12, 12);
            this.btnServices.Name = "btnServices";
            this.btnServices.Size = new System.Drawing.Size(216, 88);
            this.btnServices.TabIndex = 1;
            this.btnServices.Text = "Услуги\r\nсправочник услуг";
            this.btnServices.UseVisualStyleBackColor = false;
            this.btnServices.Click += new System.EventHandler(this.btnServices_Click);
            // 
            // btnSales
            // 
            this.btnSales.BackColor = System.Drawing.Color.FromArgb(238, 249, 246);
            this.btnSales.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSales.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(175, 219, 212);
            this.btnSales.FlatAppearance.BorderSize = 1;
            this.btnSales.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSales.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.btnSales.ForeColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.btnSales.Location = new System.Drawing.Point(531, 27);
            this.btnSales.Margin = new System.Windows.Forms.Padding(24, 24, 12, 12);
            this.btnSales.Name = "btnSales";
            this.btnSales.Size = new System.Drawing.Size(216, 88);
            this.btnSales.TabIndex = 2;
            this.btnSales.Text = "Продажи\r\nжурнал продаж";
            this.btnSales.UseVisualStyleBackColor = false;
            this.btnSales.Click += new System.EventHandler(this.btnSales_Click);
            // 
            // btnExpenses
            // 
            this.btnExpenses.BackColor = System.Drawing.Color.FromArgb(238, 249, 246);
            this.btnExpenses.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExpenses.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(175, 219, 212);
            this.btnExpenses.FlatAppearance.BorderSize = 1;
            this.btnExpenses.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExpenses.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.btnExpenses.ForeColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.btnExpenses.Location = new System.Drawing.Point(27, 127);
            this.btnExpenses.Margin = new System.Windows.Forms.Padding(24, 0, 12, 12);
            this.btnExpenses.Name = "btnExpenses";
            this.btnExpenses.Size = new System.Drawing.Size(216, 88);
            this.btnExpenses.TabIndex = 3;
            this.btnExpenses.Text = "Расходы\r\nзатраты бассейна";
            this.btnExpenses.UseVisualStyleBackColor = false;
            this.btnExpenses.Click += new System.EventHandler(this.btnExpenses_Click);
            // 
            // btnReports
            // 
            this.btnReports.BackColor = System.Drawing.Color.FromArgb(238, 249, 246);
            this.btnReports.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReports.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(175, 219, 212);
            this.btnReports.FlatAppearance.BorderSize = 1;
            this.btnReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReports.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.btnReports.ForeColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.btnReports.Location = new System.Drawing.Point(279, 127);
            this.btnReports.Margin = new System.Windows.Forms.Padding(24, 0, 12, 12);
            this.btnReports.Name = "btnReports";
            this.btnReports.Size = new System.Drawing.Size(216, 88);
            this.btnReports.TabIndex = 4;
            this.btnReports.Text = "Экономические\r\nпоказатели";
            this.btnReports.UseVisualStyleBackColor = false;
            this.btnReports.Click += new System.EventHandler(this.btnReports_Click);
            // 
            // btnSubscriptions
            // 
            this.btnSubscriptions.BackColor = System.Drawing.Color.FromArgb(238, 249, 246);
            this.btnSubscriptions.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSubscriptions.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(175, 219, 212);
            this.btnSubscriptions.FlatAppearance.BorderSize = 1;
            this.btnSubscriptions.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSubscriptions.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.btnSubscriptions.ForeColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.btnSubscriptions.Margin = new System.Windows.Forms.Padding(24, 0, 12, 12);
            this.btnSubscriptions.Name = "btnSubscriptions";
            this.btnSubscriptions.Size = new System.Drawing.Size(216, 88);
            this.btnSubscriptions.TabIndex = 5;
            this.btnSubscriptions.Text = "Абонементы\r\nкарточки и посещения";
            this.btnSubscriptions.UseVisualStyleBackColor = false;
            this.btnSubscriptions.Click += new System.EventHandler(this.btnSubscriptions_Click);
            // 
            // btnSchedule
            // 
            this.btnSchedule.BackColor = System.Drawing.Color.FromArgb(238, 249, 246);
            this.btnSchedule.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSchedule.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(175, 219, 212);
            this.btnSchedule.FlatAppearance.BorderSize = 1;
            this.btnSchedule.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSchedule.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.btnSchedule.ForeColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.btnSchedule.Margin = new System.Windows.Forms.Padding(24, 0, 12, 12);
            this.btnSchedule.Name = "btnSchedule";
            this.btnSchedule.Size = new System.Drawing.Size(216, 88);
            this.btnSchedule.TabIndex = 6;
            this.btnSchedule.Text = "Расписание\r\nсекции и запись";
            this.btnSchedule.UseVisualStyleBackColor = false;
            this.btnSchedule.Click += new System.EventHandler(this.btnSchedule_Click);
            // 
            // btnStatistics
            // 
            this.btnStatistics.BackColor = System.Drawing.Color.FromArgb(238, 249, 246);
            this.btnStatistics.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStatistics.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(175, 219, 212);
            this.btnStatistics.FlatAppearance.BorderSize = 1;
            this.btnStatistics.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStatistics.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.btnStatistics.ForeColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.btnStatistics.Margin = new System.Windows.Forms.Padding(24, 0, 12, 12);
            this.btnStatistics.Name = "btnStatistics";
            this.btnStatistics.Size = new System.Drawing.Size(216, 88);
            this.btnStatistics.TabIndex = 7;
            this.btnStatistics.Text = "Статистика\r\nдиаграммы и показатели";
            this.btnStatistics.UseVisualStyleBackColor = false;
            this.btnStatistics.Click += new System.EventHandler(this.btnStatistics_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblStatus,
            this.lblRoleInfo,
            this.lblFileStatus});
            this.statusStrip1.Location = new System.Drawing.Point(0, 598);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(960, 22);
            this.statusStrip1.TabIndex = 3;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // lblStatus
            // 
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(54, 17);
            this.lblStatus.Spring = true;
            this.lblStatus.Text = "Готово";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblRoleInfo
            // 
            this.lblRoleInfo.Name = "lblRoleInfo";
            this.lblRoleInfo.Size = new System.Drawing.Size(58, 17);
            this.lblRoleInfo.Text = "Роль: ";
            // 
            // lblFileStatus
            // 
            this.lblFileStatus.Name = "lblFileStatus";
            this.lblFileStatus.Size = new System.Drawing.Size(183, 17);
            this.lblFileStatus.Text = "Файл данных: не выбран";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(960, 620);
            this.Controls.Add(this.flowMain);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.MinimumSize = new System.Drawing.Size(800, 520);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Автоматизированная система «Бассейн ПолесГУ»";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.flowMain.ResumeLayout(false);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}

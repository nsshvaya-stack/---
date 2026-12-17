namespace PoolSystem.Forms
{
    partial class ScheduleForm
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

        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.GroupBox grpSession;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblCoach;
        private System.Windows.Forms.TextBox txtCoach;
        private System.Windows.Forms.Label lblDay;
        private System.Windows.Forms.ComboBox cmbDay;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.DateTimePicker dtpTime;
        private System.Windows.Forms.Label lblDuration;
        private System.Windows.Forms.NumericUpDown nudDuration;
        private System.Windows.Forms.Label lblCapacity;
        private System.Windows.Forms.NumericUpDown nudCapacity;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.NumericUpDown nudPrice;
        private System.Windows.Forms.Button btnAddSession;
        private System.Windows.Forms.Button btnSaveSession;
        private System.Windows.Forms.Button btnDeleteSession;
        private System.Windows.Forms.GroupBox grpSearch;
        private System.Windows.Forms.Label lblSearchCoach;
        private System.Windows.Forms.TextBox txtSearchCoach;
        private System.Windows.Forms.Label lblSearchDay;
        private System.Windows.Forms.ComboBox cmbSearchDay;
        private System.Windows.Forms.CheckBox chkUsePrice;
        private System.Windows.Forms.Label lblPriceFrom;
        private System.Windows.Forms.NumericUpDown nudPriceFrom;
        private System.Windows.Forms.Label lblPriceTo;
        private System.Windows.Forms.NumericUpDown nudPriceTo;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label lblSort;
        private System.Windows.Forms.Button btnSortSchedule;
        private System.Windows.Forms.Button btnSortPrice;
        private System.Windows.Forms.Button btnSortOccupancy;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.DataGridView dgvSessions;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSessionName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSessionCoach;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSessionSchedule;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSessionDuration;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSessionSeats;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSessionPrice;
        private System.Windows.Forms.GroupBox grpEnroll;
        private System.Windows.Forms.Label lblClientEnroll;
        private System.Windows.Forms.ComboBox cmbClientEnroll;
        private System.Windows.Forms.Button btnEnroll;
        private System.Windows.Forms.DataGridView dgvEnrollments;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEnrollClient;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEnrollDate;
        private System.Windows.Forms.Button btnCancelEnroll;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblCount;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;

        private void InitializeComponent()
        {
            this.lblHeader = new System.Windows.Forms.Label();
            this.grpSession = new System.Windows.Forms.GroupBox();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblCoach = new System.Windows.Forms.Label();
            this.txtCoach = new System.Windows.Forms.TextBox();
            this.lblDay = new System.Windows.Forms.Label();
            this.cmbDay = new System.Windows.Forms.ComboBox();
            this.lblTime = new System.Windows.Forms.Label();
            this.dtpTime = new System.Windows.Forms.DateTimePicker();
            this.lblDuration = new System.Windows.Forms.Label();
            this.nudDuration = new System.Windows.Forms.NumericUpDown();
            this.lblCapacity = new System.Windows.Forms.Label();
            this.nudCapacity = new System.Windows.Forms.NumericUpDown();
            this.lblPrice = new System.Windows.Forms.Label();
            this.nudPrice = new System.Windows.Forms.NumericUpDown();
            this.btnAddSession = new System.Windows.Forms.Button();
            this.btnSaveSession = new System.Windows.Forms.Button();
            this.btnDeleteSession = new System.Windows.Forms.Button();
            this.grpSearch = new System.Windows.Forms.GroupBox();
            this.lblSearchCoach = new System.Windows.Forms.Label();
            this.txtSearchCoach = new System.Windows.Forms.TextBox();
            this.lblSearchDay = new System.Windows.Forms.Label();
            this.cmbSearchDay = new System.Windows.Forms.ComboBox();
            this.chkUsePrice = new System.Windows.Forms.CheckBox();
            this.lblPriceFrom = new System.Windows.Forms.Label();
            this.nudPriceFrom = new System.Windows.Forms.NumericUpDown();
            this.lblPriceTo = new System.Windows.Forms.Label();
            this.nudPriceTo = new System.Windows.Forms.NumericUpDown();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblSort = new System.Windows.Forms.Label();
            this.btnSortSchedule = new System.Windows.Forms.Button();
            this.btnSortPrice = new System.Windows.Forms.Button();
            this.btnSortOccupancy = new System.Windows.Forms.Button();
            this.lblHint = new System.Windows.Forms.Label();
            this.dgvSessions = new System.Windows.Forms.DataGridView();
            this.colSessionName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSessionCoach = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSessionSchedule = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSessionDuration = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSessionSeats = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSessionPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpEnroll = new System.Windows.Forms.GroupBox();
            this.lblClientEnroll = new System.Windows.Forms.Label();
            this.cmbClientEnroll = new System.Windows.Forms.ComboBox();
            this.btnEnroll = new System.Windows.Forms.Button();
            this.dgvEnrollments = new System.Windows.Forms.DataGridView();
            this.colEnrollClient = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEnrollDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnCancelEnroll = new System.Windows.Forms.Button();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lblCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.grpSession.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDuration)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCapacity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPrice)).BeginInit();
            this.grpSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPriceFrom)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPriceTo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSessions)).BeginInit();
            this.grpEnroll.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEnrollments)).BeginInit();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblHeader
            // 
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 13.75F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.lblHeader.Location = new System.Drawing.Point(12, 9);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(700, 26);
            this.lblHeader.TabIndex = 0;
            this.lblHeader.Text = "Расписание секций и запись клиентов";
            // 
            // grpSession
            // 
            this.grpSession.Controls.Add(this.lblName);
            this.grpSession.Controls.Add(this.txtName);
            this.grpSession.Controls.Add(this.lblCoach);
            this.grpSession.Controls.Add(this.txtCoach);
            this.grpSession.Controls.Add(this.lblDay);
            this.grpSession.Controls.Add(this.cmbDay);
            this.grpSession.Controls.Add(this.lblTime);
            this.grpSession.Controls.Add(this.dtpTime);
            this.grpSession.Controls.Add(this.lblDuration);
            this.grpSession.Controls.Add(this.nudDuration);
            this.grpSession.Controls.Add(this.lblCapacity);
            this.grpSession.Controls.Add(this.nudCapacity);
            this.grpSession.Controls.Add(this.lblPrice);
            this.grpSession.Controls.Add(this.nudPrice);
            this.grpSession.Controls.Add(this.btnAddSession);
            this.grpSession.Controls.Add(this.btnSaveSession);
            this.grpSession.Controls.Add(this.btnDeleteSession);
            this.grpSession.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.grpSession.Location = new System.Drawing.Point(12, 42);
            this.grpSession.Name = "grpSession";
            this.grpSession.Size = new System.Drawing.Size(350, 326);
            this.grpSession.TabIndex = 1;
            this.grpSession.TabStop = false;
            this.grpSession.Text = "Секция (группа занятий)";
            // 
            // lblName
            // 
            this.lblName.Location = new System.Drawing.Point(16, 33);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(110, 20);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "Название:";
            this.lblName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(130, 30);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(204, 25);
            this.txtName.TabIndex = 1;
            // 
            // lblCoach
            // 
            this.lblCoach.Location = new System.Drawing.Point(16, 67);
            this.lblCoach.Name = "lblCoach";
            this.lblCoach.Size = new System.Drawing.Size(110, 20);
            this.lblCoach.TabIndex = 2;
            this.lblCoach.Text = "Тренер:";
            this.lblCoach.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtCoach
            // 
            this.txtCoach.Location = new System.Drawing.Point(130, 64);
            this.txtCoach.Name = "txtCoach";
            this.txtCoach.Size = new System.Drawing.Size(204, 25);
            this.txtCoach.TabIndex = 3;
            // 
            // lblDay
            // 
            this.lblDay.Location = new System.Drawing.Point(16, 101);
            this.lblDay.Name = "lblDay";
            this.lblDay.Size = new System.Drawing.Size(110, 20);
            this.lblDay.TabIndex = 4;
            this.lblDay.Text = "День недели:";
            this.lblDay.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbDay
            // 
            this.cmbDay.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDay.FormattingEnabled = true;
            this.cmbDay.Location = new System.Drawing.Point(130, 98);
            this.cmbDay.Name = "cmbDay";
            this.cmbDay.Size = new System.Drawing.Size(204, 25);
            this.cmbDay.TabIndex = 5;
            // 
            // lblTime
            // 
            this.lblTime.Location = new System.Drawing.Point(16, 135);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(110, 20);
            this.lblTime.TabIndex = 6;
            this.lblTime.Text = "Время начала:";
            this.lblTime.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dtpTime
            // 
            this.dtpTime.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dtpTime.Location = new System.Drawing.Point(130, 132);
            this.dtpTime.Name = "dtpTime";
            this.dtpTime.ShowUpDown = true;
            this.dtpTime.Size = new System.Drawing.Size(204, 25);
            this.dtpTime.TabIndex = 7;
            // 
            // lblDuration
            // 
            this.lblDuration.Location = new System.Drawing.Point(16, 173);
            this.lblDuration.Name = "lblDuration";
            this.lblDuration.Size = new System.Drawing.Size(86, 20);
            this.lblDuration.TabIndex = 8;
            this.lblDuration.Text = "Длительность, мин.:";
            this.lblDuration.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // nudDuration
            // 
            this.nudDuration.Increment = new decimal(new int[] { 15, 0, 0, 0 });
            this.nudDuration.Location = new System.Drawing.Point(104, 170);
            this.nudDuration.Maximum = new decimal(new int[] { 240, 0, 0, 0 });
            this.nudDuration.Minimum = new decimal(new int[] { 15, 0, 0, 0 });
            this.nudDuration.Name = "nudDuration";
            this.nudDuration.Size = new System.Drawing.Size(70, 25);
            this.nudDuration.TabIndex = 9;
            this.nudDuration.Value = new decimal(new int[] { 60, 0, 0, 0 });
            // 
            // lblCapacity
            // 
            this.lblCapacity.Location = new System.Drawing.Point(182, 173);
            this.lblCapacity.Name = "lblCapacity";
            this.lblCapacity.Size = new System.Drawing.Size(86, 20);
            this.lblCapacity.TabIndex = 10;
            this.lblCapacity.Text = "Лимит мест:";
            this.lblCapacity.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // nudCapacity
            // 
            this.nudCapacity.Location = new System.Drawing.Point(270, 170);
            this.nudCapacity.Maximum = new decimal(new int[] { 40, 0, 0, 0 });
            this.nudCapacity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudCapacity.Name = "nudCapacity";
            this.nudCapacity.Size = new System.Drawing.Size(64, 25);
            this.nudCapacity.TabIndex = 11;
            this.nudCapacity.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // lblPrice
            // 
            this.lblPrice.Location = new System.Drawing.Point(16, 209);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(110, 20);
            this.lblPrice.TabIndex = 12;
            this.lblPrice.Text = "Цена, руб. (мес.):";
            this.lblPrice.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // nudPrice
            // 
            this.nudPrice.DecimalPlaces = 2;
            this.nudPrice.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
            this.nudPrice.Location = new System.Drawing.Point(130, 206);
            this.nudPrice.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            this.nudPrice.Name = "nudPrice";
            this.nudPrice.Size = new System.Drawing.Size(90, 25);
            this.nudPrice.TabIndex = 13;
            this.nudPrice.Value = new decimal(new int[] { 25, 0, 0, 0 });
            // 
            // btnAddSession
            // 
            this.btnAddSession.BackColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.btnAddSession.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddSession.FlatAppearance.BorderSize = 0;
            this.btnAddSession.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddSession.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnAddSession.ForeColor = System.Drawing.Color.White;
            this.btnAddSession.Location = new System.Drawing.Point(16, 244);
            this.btnAddSession.Name = "btnAddSession";
            this.btnAddSession.Size = new System.Drawing.Size(155, 34);
            this.btnAddSession.TabIndex = 14;
            this.btnAddSession.Text = "Добавить секцию";
            this.btnAddSession.UseVisualStyleBackColor = false;
            this.btnAddSession.Click += new System.EventHandler(this.btnAddSession_Click);
            // 
            // btnSaveSession
            // 
            this.btnSaveSession.Location = new System.Drawing.Point(179, 244);
            this.btnSaveSession.Name = "btnSaveSession";
            this.btnSaveSession.Size = new System.Drawing.Size(155, 34);
            this.btnSaveSession.TabIndex = 15;
            this.btnSaveSession.Text = "Сохранить изменения";
            this.btnSaveSession.Click += new System.EventHandler(this.btnSaveSession_Click);
            // 
            // btnDeleteSession
            // 
            this.btnDeleteSession.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeleteSession.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(178, 34, 34);
            this.btnDeleteSession.FlatAppearance.BorderSize = 1;
            this.btnDeleteSession.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteSession.ForeColor = System.Drawing.Color.FromArgb(178, 34, 34);
            this.btnDeleteSession.Location = new System.Drawing.Point(16, 284);
            this.btnDeleteSession.Name = "btnDeleteSession";
            this.btnDeleteSession.Size = new System.Drawing.Size(318, 32);
            this.btnDeleteSession.TabIndex = 16;
            this.btnDeleteSession.Text = "Удалить выбранную секцию";
            this.btnDeleteSession.UseVisualStyleBackColor = true;
            this.btnDeleteSession.Click += new System.EventHandler(this.btnDeleteSession_Click);
            // 
            // grpSearch
            // 
            this.grpSearch.Controls.Add(this.lblSearchCoach);
            this.grpSearch.Controls.Add(this.txtSearchCoach);
            this.grpSearch.Controls.Add(this.lblSearchDay);
            this.grpSearch.Controls.Add(this.cmbSearchDay);
            this.grpSearch.Controls.Add(this.chkUsePrice);
            this.grpSearch.Controls.Add(this.lblPriceFrom);
            this.grpSearch.Controls.Add(this.nudPriceFrom);
            this.grpSearch.Controls.Add(this.lblPriceTo);
            this.grpSearch.Controls.Add(this.nudPriceTo);
            this.grpSearch.Controls.Add(this.btnSearch);
            this.grpSearch.Controls.Add(this.btnReset);
            this.grpSearch.Controls.Add(this.lblSort);
            this.grpSearch.Controls.Add(this.btnSortSchedule);
            this.grpSearch.Controls.Add(this.btnSortPrice);
            this.grpSearch.Controls.Add(this.btnSortOccupancy);
            this.grpSearch.Controls.Add(this.lblHint);
            this.grpSearch.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.grpSearch.Location = new System.Drawing.Point(374, 42);
            this.grpSearch.Name = "grpSearch";
            this.grpSearch.Size = new System.Drawing.Size(634, 326);
            this.grpSearch.TabIndex = 2;
            this.grpSearch.TabStop = false;
            this.grpSearch.Text = "Поиск и сортировка расписания";
            // 
            // lblSearchCoach
            // 
            this.lblSearchCoach.Location = new System.Drawing.Point(16, 33);
            this.lblSearchCoach.Name = "lblSearchCoach";
            this.lblSearchCoach.Size = new System.Drawing.Size(120, 20);
            this.lblSearchCoach.TabIndex = 0;
            this.lblSearchCoach.Text = "Тренер (часть):";
            this.lblSearchCoach.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtSearchCoach
            // 
            this.txtSearchCoach.Location = new System.Drawing.Point(140, 30);
            this.txtSearchCoach.Name = "txtSearchCoach";
            this.txtSearchCoach.Size = new System.Drawing.Size(160, 25);
            this.txtSearchCoach.TabIndex = 1;
            // 
            // lblSearchDay
            // 
            this.lblSearchDay.Location = new System.Drawing.Point(316, 33);
            this.lblSearchDay.Name = "lblSearchDay";
            this.lblSearchDay.Size = new System.Drawing.Size(50, 20);
            this.lblSearchDay.TabIndex = 2;
            this.lblSearchDay.Text = "День:";
            this.lblSearchDay.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbSearchDay
            // 
            this.cmbSearchDay.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSearchDay.FormattingEnabled = true;
            this.cmbSearchDay.Location = new System.Drawing.Point(370, 30);
            this.cmbSearchDay.Name = "cmbSearchDay";
            this.cmbSearchDay.Size = new System.Drawing.Size(130, 25);
            this.cmbSearchDay.TabIndex = 3;
            // 
            // chkUsePrice
            // 
            this.chkUsePrice.AutoSize = true;
            this.chkUsePrice.Location = new System.Drawing.Point(16, 75);
            this.chkUsePrice.Name = "chkUsePrice";
            this.chkUsePrice.Size = new System.Drawing.Size(126, 21);
            this.chkUsePrice.TabIndex = 4;
            this.chkUsePrice.Text = "Фильтр по цене:";
            this.chkUsePrice.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.chkUsePrice.UseVisualStyleBackColor = true;
            // 
            // lblPriceFrom
            // 
            this.lblPriceFrom.Location = new System.Drawing.Point(150, 74);
            this.lblPriceFrom.Name = "lblPriceFrom";
            this.lblPriceFrom.Size = new System.Drawing.Size(34, 20);
            this.lblPriceFrom.TabIndex = 5;
            this.lblPriceFrom.Text = "от";
            this.lblPriceFrom.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // nudPriceFrom
            // 
            this.nudPriceFrom.DecimalPlaces = 2;
            this.nudPriceFrom.Location = new System.Drawing.Point(188, 71);
            this.nudPriceFrom.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            this.nudPriceFrom.Name = "nudPriceFrom";
            this.nudPriceFrom.Size = new System.Drawing.Size(80, 25);
            this.nudPriceFrom.TabIndex = 6;
            // 
            // lblPriceTo
            // 
            this.lblPriceTo.Location = new System.Drawing.Point(276, 74);
            this.lblPriceTo.Name = "lblPriceTo";
            this.lblPriceTo.Size = new System.Drawing.Size(24, 20);
            this.lblPriceTo.TabIndex = 7;
            this.lblPriceTo.Text = "до";
            this.lblPriceTo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // nudPriceTo
            // 
            this.nudPriceTo.DecimalPlaces = 2;
            this.nudPriceTo.Location = new System.Drawing.Point(304, 71);
            this.nudPriceTo.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            this.nudPriceTo.Name = "nudPriceTo";
            this.nudPriceTo.Size = new System.Drawing.Size(80, 25);
            this.nudPriceTo.TabIndex = 8;
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(400, 67);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(110, 32);
            this.btnSearch.TabIndex = 9;
            this.btnSearch.Text = "Найти";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(520, 67);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(100, 32);
            this.btnReset.TabIndex = 10;
            this.btnReset.Text = "Сбросить";
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(860, 6);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(148, 32);
            this.btnRefresh.TabIndex = 30;
            this.btnRefresh.Text = "Обновить";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // lblSort
            // 
            this.lblSort.Location = new System.Drawing.Point(16, 119);
            this.lblSort.Name = "lblSort";
            this.lblSort.Size = new System.Drawing.Size(90, 20);
            this.lblSort.TabIndex = 11;
            this.lblSort.Text = "Сортировка:";
            this.lblSort.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnSortSchedule
            // 
            this.btnSortSchedule.Location = new System.Drawing.Point(110, 112);
            this.btnSortSchedule.Name = "btnSortSchedule";
            this.btnSortSchedule.Size = new System.Drawing.Size(170, 32);
            this.btnSortSchedule.TabIndex = 12;
            this.btnSortSchedule.Text = "По расписанию";
            this.btnSortSchedule.Click += new System.EventHandler(this.btnSortSchedule_Click);
            // 
            // btnSortPrice
            // 
            this.btnSortPrice.Location = new System.Drawing.Point(288, 112);
            this.btnSortPrice.Name = "btnSortPrice";
            this.btnSortPrice.Size = new System.Drawing.Size(150, 32);
            this.btnSortPrice.TabIndex = 13;
            this.btnSortPrice.Text = "По цене";
            this.btnSortPrice.Click += new System.EventHandler(this.btnSortPrice_Click);
            // 
            // btnSortOccupancy
            // 
            this.btnSortOccupancy.Location = new System.Drawing.Point(446, 112);
            this.btnSortOccupancy.Name = "btnSortOccupancy";
            this.btnSortOccupancy.Size = new System.Drawing.Size(174, 32);
            this.btnSortOccupancy.TabIndex = 14;
            this.btnSortOccupancy.Text = "По заполненности";
            this.btnSortOccupancy.Click += new System.EventHandler(this.btnSortOccupancy_Click);
            // 
            // lblHint
            // 
            this.lblHint.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblHint.ForeColor = System.Drawing.Color.FromArgb(102, 120, 117);
            this.lblHint.Location = new System.Drawing.Point(16, 160);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(602, 150);
            this.lblHint.TabIndex = 15;
            this.lblHint.Text = "Выберите секцию в таблице — в нижней части окна отобразятся записанные клиенты, их можно записать или отменить запись.\n\nПри записи контролируется: лимит мест группы и отсутствие повторной записи одного клиента в ту же секцию.\n\nПолностью заполненные группы подсвечиваются в таблице.";
            // 
            // dgvSessions
            // 
            this.dgvSessions.AllowUserToAddRows = false;
            this.dgvSessions.AllowUserToDeleteRows = false;
            this.dgvSessions.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvSessions.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSessions.BackgroundColor = System.Drawing.Color.White;
            this.dgvSessions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSessions.AutoGenerateColumns = false;
            this.dgvSessions.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSessionName,
            this.colSessionCoach,
            this.colSessionSchedule,
            this.colSessionDuration,
            this.colSessionSeats,
            this.colSessionPrice});
            this.dgvSessions.Location = new System.Drawing.Point(12, 382);
            this.dgvSessions.Name = "dgvSessions";
            this.dgvSessions.ReadOnly = true;
            this.dgvSessions.RowHeadersVisible = false;
            this.dgvSessions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSessions.Size = new System.Drawing.Size(996, 170);
            this.dgvSessions.TabIndex = 3;
            this.dgvSessions.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvSessions_CellFormatting);
            this.dgvSessions.SelectionChanged += new System.EventHandler(this.dgvSessions_SelectionChanged);
            // 
            // colSessionName
            // 
            this.colSessionName.DataPropertyName = "Name";
            this.colSessionName.FillWeight = 170F;
            this.colSessionName.HeaderText = "Секция";
            this.colSessionName.Name = "colSessionName";
            this.colSessionName.ReadOnly = true;
            // 
            // colSessionCoach
            // 
            this.colSessionCoach.DataPropertyName = "Coach";
            this.colSessionCoach.FillWeight = 190F;
            this.colSessionCoach.HeaderText = "Тренер";
            this.colSessionCoach.Name = "colSessionCoach";
            this.colSessionCoach.ReadOnly = true;
            // 
            // colSessionSchedule
            // 
            this.colSessionSchedule.DataPropertyName = "ScheduleText";
            this.colSessionSchedule.FillWeight = 110F;
            this.colSessionSchedule.HeaderText = "Расписание";
            this.colSessionSchedule.Name = "colSessionSchedule";
            this.colSessionSchedule.ReadOnly = true;
            // 
            // colSessionDuration
            // 
            this.colSessionDuration.DataPropertyName = "DurationText";
            this.colSessionDuration.FillWeight = 90F;
            this.colSessionDuration.HeaderText = "Длит., мин";
            this.colSessionDuration.Name = "colSessionDuration";
            this.colSessionDuration.ReadOnly = true;
            // 
            // colSessionSeats
            // 
            this.colSessionSeats.DataPropertyName = "SeatsText";
            this.colSessionSeats.FillWeight = 110F;
            this.colSessionSeats.HeaderText = "Места (занято/всего)";
            this.colSessionSeats.Name = "colSessionSeats";
            this.colSessionSeats.ReadOnly = true;
            // 
            // colSessionPrice
            // 
            this.colSessionPrice.DataPropertyName = "PriceText";
            this.colSessionPrice.FillWeight = 90F;
            this.colSessionPrice.HeaderText = "Цена, руб.";
            this.colSessionPrice.Name = "colSessionPrice";
            this.colSessionPrice.ReadOnly = true;
            // 
            // grpEnroll
            // 
            this.grpEnroll.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpEnroll.Controls.Add(this.lblClientEnroll);
            this.grpEnroll.Controls.Add(this.cmbClientEnroll);
            this.grpEnroll.Controls.Add(this.btnEnroll);
            this.grpEnroll.Controls.Add(this.dgvEnrollments);
            this.grpEnroll.Controls.Add(this.btnCancelEnroll);
            this.grpEnroll.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.grpEnroll.Location = new System.Drawing.Point(12, 562);
            this.grpEnroll.Name = "grpEnroll";
            this.grpEnroll.Size = new System.Drawing.Size(996, 110);
            this.grpEnroll.TabIndex = 4;
            this.grpEnroll.TabStop = false;
            this.grpEnroll.Text = "Запись клиентов в выбранную секцию";
            // 
            // lblClientEnroll
            // 
            this.lblClientEnroll.Location = new System.Drawing.Point(16, 40);
            this.lblClientEnroll.Name = "lblClientEnroll";
            this.lblClientEnroll.Size = new System.Drawing.Size(70, 20);
            this.lblClientEnroll.TabIndex = 0;
            this.lblClientEnroll.Text = "Клиент:";
            this.lblClientEnroll.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbClientEnroll
            // 
            this.cmbClientEnroll.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbClientEnroll.FormattingEnabled = true;
            this.cmbClientEnroll.Location = new System.Drawing.Point(90, 37);
            this.cmbClientEnroll.Name = "cmbClientEnroll";
            this.cmbClientEnroll.Size = new System.Drawing.Size(200, 25);
            this.cmbClientEnroll.TabIndex = 1;
            // 
            // btnEnroll
            // 
            this.btnEnroll.BackColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.btnEnroll.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEnroll.FlatAppearance.BorderSize = 0;
            this.btnEnroll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEnroll.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnEnroll.ForeColor = System.Drawing.Color.White;
            this.btnEnroll.Location = new System.Drawing.Point(300, 33);
            this.btnEnroll.Name = "btnEnroll";
            this.btnEnroll.Size = new System.Drawing.Size(146, 34);
            this.btnEnroll.TabIndex = 2;
            this.btnEnroll.Text = "Записать клиента";
            this.btnEnroll.UseVisualStyleBackColor = false;
            this.btnEnroll.Click += new System.EventHandler(this.btnEnroll_Click);
            // 
            // dgvEnrollments
            // 
            this.dgvEnrollments.AllowUserToAddRows = false;
            this.dgvEnrollments.AllowUserToDeleteRows = false;
            this.dgvEnrollments.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvEnrollments.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvEnrollments.BackgroundColor = System.Drawing.Color.White;
            this.dgvEnrollments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEnrollments.AutoGenerateColumns = false;
            this.dgvEnrollments.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colEnrollClient,
            this.colEnrollDate});
            this.dgvEnrollments.Location = new System.Drawing.Point(460, 18);
            this.dgvEnrollments.Name = "dgvEnrollments";
            this.dgvEnrollments.ReadOnly = true;
            this.dgvEnrollments.RowHeadersVisible = false;
            this.dgvEnrollments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEnrollments.Size = new System.Drawing.Size(382, 84);
            this.dgvEnrollments.TabIndex = 3;
            // 
            // colEnrollClient
            // 
            this.colEnrollClient.DataPropertyName = "ClientFullName";
            this.colEnrollClient.FillWeight = 160F;
            this.colEnrollClient.HeaderText = "Клиент";
            this.colEnrollClient.Name = "colEnrollClient";
            this.colEnrollClient.ReadOnly = true;
            // 
            // colEnrollDate
            // 
            this.colEnrollDate.DataPropertyName = "EnrolledAtText";
            this.colEnrollDate.FillWeight = 90F;
            this.colEnrollDate.HeaderText = "Записан";
            this.colEnrollDate.Name = "colEnrollDate";
            this.colEnrollDate.ReadOnly = true;
            // 
            // btnCancelEnroll
            // 
            this.btnCancelEnroll.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancelEnroll.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancelEnroll.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(178, 34, 34);
            this.btnCancelEnroll.FlatAppearance.BorderSize = 1;
            this.btnCancelEnroll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelEnroll.ForeColor = System.Drawing.Color.FromArgb(178, 34, 34);
            this.btnCancelEnroll.Location = new System.Drawing.Point(856, 33);
            this.btnCancelEnroll.Name = "btnCancelEnroll";
            this.btnCancelEnroll.Size = new System.Drawing.Size(126, 34);
            this.btnCancelEnroll.TabIndex = 4;
            this.btnCancelEnroll.Text = "Отменить запись";
            this.btnCancelEnroll.UseVisualStyleBackColor = true;
            this.btnCancelEnroll.Click += new System.EventHandler(this.btnCancelEnroll_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblCount,
            this.lblStatus});
            this.statusStrip1.Location = new System.Drawing.Point(0, 678);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1020, 22);
            this.statusStrip1.TabIndex = 5;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // lblCount
            // 
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(109, 17);
            this.lblCount.Spring = true;
            this.lblCount.Text = "Всего секций: 0";
            this.lblCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblStatus
            // 
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(46, 17);
            this.lblStatus.Text = "Готово";
            // 
            // ScheduleForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1020, 700);
            this.Controls.Add(this.lblHeader);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.grpEnroll);
            this.Controls.Add(this.dgvSessions);
            this.Controls.Add(this.grpSearch);
            this.Controls.Add(this.grpSession);
            this.Controls.Add(this.statusStrip1);
            this.MinimumSize = new System.Drawing.Size(900, 620);
            this.Name = "ScheduleForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Расписание секций — школа плавания бассейна";
            this.grpSession.ResumeLayout(false);
            this.grpSession.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDuration)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCapacity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPrice)).EndInit();
            this.grpSearch.ResumeLayout(false);
            this.grpSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPriceFrom)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPriceTo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSessions)).EndInit();
            this.grpEnroll.ResumeLayout(false);
            this.grpEnroll.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEnrollments)).EndInit();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}

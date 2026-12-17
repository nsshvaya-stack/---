namespace PoolSystem.Forms
{
    partial class SubscriptionCardsForm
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
        private System.Windows.Forms.GroupBox grpIssue;
        private System.Windows.Forms.Label lblClient;
        private System.Windows.Forms.ComboBox cmbClient;
        private System.Windows.Forms.Label lblService;
        private System.Windows.Forms.ComboBox cmbService;
        private System.Windows.Forms.Label lblVisits;
        private System.Windows.Forms.NumericUpDown nudVisits;
        private System.Windows.Forms.Label lblVisitsHint;
        private System.Windows.Forms.Label lblDays;
        private System.Windows.Forms.NumericUpDown nudDays;
        private System.Windows.Forms.Label lblCost;
        private System.Windows.Forms.TextBox txtCost;
        private System.Windows.Forms.Button btnIssue;
        private System.Windows.Forms.GroupBox grpSearch;
        private System.Windows.Forms.Label lblSearchClient;
        private System.Windows.Forms.TextBox txtSearchClient;
        private System.Windows.Forms.Label lblSearchStatus;
        private System.Windows.Forms.ComboBox cmbSearchStatus;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label lblSort;
        private System.Windows.Forms.Button btnSortDate;
        private System.Windows.Forms.Button btnSortRemaining;
        private System.Windows.Forms.Button btnSortClient;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Button btnUseVisit;
        private System.Windows.Forms.Button btnDeleteCard;
        private System.Windows.Forms.Button btnExportCsv;
        private System.Windows.Forms.DataGridView dgvCards;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCardId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCardClient;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCardService;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCardPurchase;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCardUntil;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCardVisits;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCardCost;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCardStatus;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblCount;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;

        private void InitializeComponent()
        {
            this.lblHeader = new System.Windows.Forms.Label();
            this.grpIssue = new System.Windows.Forms.GroupBox();
            this.lblClient = new System.Windows.Forms.Label();
            this.cmbClient = new System.Windows.Forms.ComboBox();
            this.lblService = new System.Windows.Forms.Label();
            this.cmbService = new System.Windows.Forms.ComboBox();
            this.lblVisits = new System.Windows.Forms.Label();
            this.nudVisits = new System.Windows.Forms.NumericUpDown();
            this.lblVisitsHint = new System.Windows.Forms.Label();
            this.lblDays = new System.Windows.Forms.Label();
            this.nudDays = new System.Windows.Forms.NumericUpDown();
            this.lblCost = new System.Windows.Forms.Label();
            this.txtCost = new System.Windows.Forms.TextBox();
            this.btnIssue = new System.Windows.Forms.Button();
            this.grpSearch = new System.Windows.Forms.GroupBox();
            this.lblSearchClient = new System.Windows.Forms.Label();
            this.txtSearchClient = new System.Windows.Forms.TextBox();
            this.lblSearchStatus = new System.Windows.Forms.Label();
            this.cmbSearchStatus = new System.Windows.Forms.ComboBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblSort = new System.Windows.Forms.Label();
            this.btnSortDate = new System.Windows.Forms.Button();
            this.btnSortRemaining = new System.Windows.Forms.Button();
            this.btnSortClient = new System.Windows.Forms.Button();
            this.lblHint = new System.Windows.Forms.Label();
            this.btnUseVisit = new System.Windows.Forms.Button();
            this.btnDeleteCard = new System.Windows.Forms.Button();
            this.btnExportCsv = new System.Windows.Forms.Button();
            this.dgvCards = new System.Windows.Forms.DataGridView();
            this.colCardId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCardClient = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCardService = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCardPurchase = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCardUntil = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCardVisits = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCardCost = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCardStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lblCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.grpIssue.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudVisits)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDays)).BeginInit();
            this.grpSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCards)).BeginInit();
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
            this.lblHeader.Text = "Абонементы и контроль посещений";
            // 
            // grpIssue
            // 
            this.grpIssue.Controls.Add(this.lblClient);
            this.grpIssue.Controls.Add(this.cmbClient);
            this.grpIssue.Controls.Add(this.lblService);
            this.grpIssue.Controls.Add(this.cmbService);
            this.grpIssue.Controls.Add(this.lblVisits);
            this.grpIssue.Controls.Add(this.nudVisits);
            this.grpIssue.Controls.Add(this.lblVisitsHint);
            this.grpIssue.Controls.Add(this.lblDays);
            this.grpIssue.Controls.Add(this.nudDays);
            this.grpIssue.Controls.Add(this.lblCost);
            this.grpIssue.Controls.Add(this.txtCost);
            this.grpIssue.Controls.Add(this.btnIssue);
            this.grpIssue.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.grpIssue.Location = new System.Drawing.Point(12, 42);
            this.grpIssue.Name = "grpIssue";
            this.grpIssue.Size = new System.Drawing.Size(330, 240);
            this.grpIssue.TabIndex = 1;
            this.grpIssue.TabStop = false;
            this.grpIssue.Text = "Оформление новой карточки";
            // 
            // lblClient
            // 
            this.lblClient.Location = new System.Drawing.Point(16, 33);
            this.lblClient.Name = "lblClient";
            this.lblClient.Size = new System.Drawing.Size(110, 20);
            this.lblClient.TabIndex = 0;
            this.lblClient.Text = "Клиент:";
            this.lblClient.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbClient
            // 
            this.cmbClient.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbClient.FormattingEnabled = true;
            this.cmbClient.Location = new System.Drawing.Point(130, 30);
            this.cmbClient.Name = "cmbClient";
            this.cmbClient.Size = new System.Drawing.Size(184, 25);
            this.cmbClient.TabIndex = 1;
            // 
            // lblService
            // 
            this.lblService.Location = new System.Drawing.Point(16, 67);
            this.lblService.Name = "lblService";
            this.lblService.Size = new System.Drawing.Size(110, 20);
            this.lblService.TabIndex = 2;
            this.lblService.Text = "Услуга:";
            this.lblService.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbService
            // 
            this.cmbService.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbService.FormattingEnabled = true;
            this.cmbService.Location = new System.Drawing.Point(130, 64);
            this.cmbService.Name = "cmbService";
            this.cmbService.Size = new System.Drawing.Size(184, 25);
            this.cmbService.TabIndex = 3;
            this.cmbService.SelectedIndexChanged += new System.EventHandler(this.cmbService_SelectedIndexChanged);
            // 
            // lblVisits
            // 
            this.lblVisits.Location = new System.Drawing.Point(16, 101);
            this.lblVisits.Name = "lblVisits";
            this.lblVisits.Size = new System.Drawing.Size(110, 20);
            this.lblVisits.TabIndex = 4;
            this.lblVisits.Text = "Посещения:";
            this.lblVisits.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // nudVisits
            // 
            this.nudVisits.Location = new System.Drawing.Point(130, 98);
            this.nudVisits.Maximum = new decimal(new int[] { 99, 0, 0, 0 });
            this.nudVisits.Name = "nudVisits";
            this.nudVisits.Size = new System.Drawing.Size(90, 25);
            this.nudVisits.TabIndex = 5;
            this.nudVisits.Value = new decimal(new int[] { 8, 0, 0, 0 });
            // 
            // lblVisitsHint
            // 
            this.lblVisitsHint.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblVisitsHint.ForeColor = System.Drawing.Color.FromArgb(102, 120, 117);
            this.lblVisitsHint.Location = new System.Drawing.Point(226, 101);
            this.lblVisitsHint.Name = "lblVisitsHint";
            this.lblVisitsHint.Size = new System.Drawing.Size(96, 20);
            this.lblVisitsHint.TabIndex = 6;
            this.lblVisitsHint.Text = "0 — безлимит";
            this.lblVisitsHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDays
            // 
            this.lblDays.Location = new System.Drawing.Point(16, 135);
            this.lblDays.Name = "lblDays";
            this.lblDays.Size = new System.Drawing.Size(110, 20);
            this.lblDays.TabIndex = 7;
            this.lblDays.Text = "Срок, дней:";
            this.lblDays.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // nudDays
            // 
            this.nudDays.Location = new System.Drawing.Point(130, 132);
            this.nudDays.Maximum = new decimal(new int[] { 365, 0, 0, 0 });
            this.nudDays.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudDays.Name = "nudDays";
            this.nudDays.Size = new System.Drawing.Size(90, 25);
            this.nudDays.TabIndex = 8;
            this.nudDays.Value = new decimal(new int[] { 30, 0, 0, 0 });
            // 
            // lblCost
            // 
            this.lblCost.Location = new System.Drawing.Point(16, 169);
            this.lblCost.Name = "lblCost";
            this.lblCost.Size = new System.Drawing.Size(110, 20);
            this.lblCost.TabIndex = 9;
            this.lblCost.Text = "Стоимость, руб.:";
            this.lblCost.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtCost
            // 
            this.txtCost.BackColor = System.Drawing.SystemColors.Control;
            this.txtCost.Location = new System.Drawing.Point(130, 166);
            this.txtCost.Name = "txtCost";
            this.txtCost.ReadOnly = true;
            this.txtCost.Size = new System.Drawing.Size(90, 25);
            this.txtCost.TabIndex = 10;
            // 
            // btnIssue
            // 
            this.btnIssue.BackColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.btnIssue.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnIssue.FlatAppearance.BorderSize = 0;
            this.btnIssue.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIssue.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnIssue.ForeColor = System.Drawing.Color.White;
            this.btnIssue.Location = new System.Drawing.Point(16, 198);
            this.btnIssue.Name = "btnIssue";
            this.btnIssue.Size = new System.Drawing.Size(298, 32);
            this.btnIssue.TabIndex = 11;
            this.btnIssue.Text = "Оформить карточку";
            this.btnIssue.UseVisualStyleBackColor = false;
            this.btnIssue.Click += new System.EventHandler(this.btnIssue_Click);
            // 
            // grpSearch
            // 
            this.grpSearch.Controls.Add(this.lblSearchClient);
            this.grpSearch.Controls.Add(this.txtSearchClient);
            this.grpSearch.Controls.Add(this.lblSearchStatus);
            this.grpSearch.Controls.Add(this.cmbSearchStatus);
            this.grpSearch.Controls.Add(this.btnSearch);
            this.grpSearch.Controls.Add(this.btnReset);
            this.grpSearch.Controls.Add(this.btnRefresh);
            this.grpSearch.Controls.Add(this.lblSort);
            this.grpSearch.Controls.Add(this.btnSortDate);
            this.grpSearch.Controls.Add(this.btnSortRemaining);
            this.grpSearch.Controls.Add(this.btnSortClient);
            this.grpSearch.Controls.Add(this.lblHint);
            this.grpSearch.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.grpSearch.Location = new System.Drawing.Point(354, 42);
            this.grpSearch.Name = "grpSearch";
            this.grpSearch.Size = new System.Drawing.Size(654, 240);
            this.grpSearch.TabIndex = 2;
            this.grpSearch.TabStop = false;
            this.grpSearch.Text = "Поиск и сортировка";
            // 
            // lblSearchClient
            // 
            this.lblSearchClient.Location = new System.Drawing.Point(16, 33);
            this.lblSearchClient.Name = "lblSearchClient";
            this.lblSearchClient.Size = new System.Drawing.Size(110, 20);
            this.lblSearchClient.TabIndex = 0;
            this.lblSearchClient.Text = "Клиент (часть):";
            this.lblSearchClient.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtSearchClient
            // 
            this.txtSearchClient.Location = new System.Drawing.Point(130, 30);
            this.txtSearchClient.Name = "txtSearchClient";
            this.txtSearchClient.Size = new System.Drawing.Size(200, 25);
            this.txtSearchClient.TabIndex = 1;
            // 
            // lblSearchStatus
            // 
            this.lblSearchStatus.Location = new System.Drawing.Point(346, 33);
            this.lblSearchStatus.Name = "lblSearchStatus";
            this.lblSearchStatus.Size = new System.Drawing.Size(60, 20);
            this.lblSearchStatus.TabIndex = 2;
            this.lblSearchStatus.Text = "Статус:";
            this.lblSearchStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbSearchStatus
            // 
            this.cmbSearchStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSearchStatus.FormattingEnabled = true;
            this.cmbSearchStatus.Location = new System.Drawing.Point(410, 30);
            this.cmbSearchStatus.Name = "cmbSearchStatus";
            this.cmbSearchStatus.Size = new System.Drawing.Size(180, 25);
            this.cmbSearchStatus.TabIndex = 3;
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(130, 68);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(110, 32);
            this.btnSearch.TabIndex = 4;
            this.btnSearch.Text = "Найти";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(250, 68);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(110, 32);
            this.btnReset.TabIndex = 5;
            this.btnReset.Text = "Сбросить";
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(366, 68);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(110, 32);
            this.btnRefresh.TabIndex = 30;
            this.btnRefresh.Text = "Обновить";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // lblSort
            // 
            this.lblSort.Location = new System.Drawing.Point(16, 123);
            this.lblSort.Name = "lblSort";
            this.lblSort.Size = new System.Drawing.Size(90, 20);
            this.lblSort.TabIndex = 6;
            this.lblSort.Text = "Сортировка:";
            this.lblSort.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnSortDate
            // 
            this.btnSortDate.Location = new System.Drawing.Point(110, 116);
            this.btnSortDate.Name = "btnSortDate";
            this.btnSortDate.Size = new System.Drawing.Size(180, 32);
            this.btnSortDate.TabIndex = 7;
            this.btnSortDate.Text = "По дате оформления";
            this.btnSortDate.Click += new System.EventHandler(this.btnSortDate_Click);
            // 
            // btnSortRemaining
            // 
            this.btnSortRemaining.Location = new System.Drawing.Point(300, 116);
            this.btnSortRemaining.Name = "btnSortRemaining";
            this.btnSortRemaining.Size = new System.Drawing.Size(180, 32);
            this.btnSortRemaining.TabIndex = 8;
            this.btnSortRemaining.Text = "По остатку посещений";
            this.btnSortRemaining.Click += new System.EventHandler(this.btnSortRemaining_Click);
            // 
            // btnSortClient
            // 
            this.btnSortClient.Location = new System.Drawing.Point(490, 116);
            this.btnSortClient.Name = "btnSortClient";
            this.btnSortClient.Size = new System.Drawing.Size(150, 32);
            this.btnSortClient.TabIndex = 9;
            this.btnSortClient.Text = "По клиенту";
            this.btnSortClient.Click += new System.EventHandler(this.btnSortClient_Click);
            // 
            // lblHint
            // 
            this.lblHint.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblHint.ForeColor = System.Drawing.Color.FromArgb(102, 120, 117);
            this.lblHint.Location = new System.Drawing.Point(16, 164);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(624, 60);
            this.lblHint.TabIndex = 10;
            this.lblHint.Text = "Статус карточки определяется автоматически: по сроку действия и остатку посещений. Безлимитная карточка действует до окончания срока.";
            // 
            // btnUseVisit
            // 
            this.btnUseVisit.BackColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.btnUseVisit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUseVisit.FlatAppearance.BorderSize = 0;
            this.btnUseVisit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUseVisit.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnUseVisit.ForeColor = System.Drawing.Color.White;
            this.btnUseVisit.Location = new System.Drawing.Point(12, 294);
            this.btnUseVisit.Name = "btnUseVisit";
            this.btnUseVisit.Size = new System.Drawing.Size(220, 38);
            this.btnUseVisit.TabIndex = 3;
            this.btnUseVisit.Text = "Отметить посещение";
            this.btnUseVisit.UseVisualStyleBackColor = false;
            this.btnUseVisit.Click += new System.EventHandler(this.btnUseVisit_Click);
            // 
            // btnDeleteCard
            // 
            this.btnDeleteCard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeleteCard.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(178, 34, 34);
            this.btnDeleteCard.FlatAppearance.BorderSize = 1;
            this.btnDeleteCard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteCard.ForeColor = System.Drawing.Color.FromArgb(178, 34, 34);
            this.btnDeleteCard.Location = new System.Drawing.Point(242, 294);
            this.btnDeleteCard.Name = "btnDeleteCard";
            this.btnDeleteCard.Size = new System.Drawing.Size(190, 38);
            this.btnDeleteCard.TabIndex = 4;
            this.btnDeleteCard.Text = "Удалить карточку";
            this.btnDeleteCard.UseVisualStyleBackColor = true;
            this.btnDeleteCard.Click += new System.EventHandler(this.btnDeleteCard_Click);
            // 
            // btnExportCsv
            // 
            this.btnExportCsv.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExportCsv.Location = new System.Drawing.Point(442, 294);
            this.btnExportCsv.Name = "btnExportCsv";
            this.btnExportCsv.Size = new System.Drawing.Size(210, 38);
            this.btnExportCsv.TabIndex = 5;
            this.btnExportCsv.Text = "Выгрузить в CSV (Excel)";
            this.btnExportCsv.Click += new System.EventHandler(this.btnExportCsv_Click);
            // 
            // dgvCards
            // 
            this.dgvCards.AllowUserToAddRows = false;
            this.dgvCards.AllowUserToDeleteRows = false;
            this.dgvCards.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvCards.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCards.BackgroundColor = System.Drawing.Color.White;
            this.dgvCards.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCards.AutoGenerateColumns = false;
            this.dgvCards.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCardId,
            this.colCardClient,
            this.colCardService,
            this.colCardPurchase,
            this.colCardUntil,
            this.colCardVisits,
            this.colCardCost,
            this.colCardStatus});
            this.dgvCards.Location = new System.Drawing.Point(12, 344);
            this.dgvCards.Name = "dgvCards";
            this.dgvCards.ReadOnly = true;
            this.dgvCards.RowHeadersVisible = false;
            this.dgvCards.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCards.Size = new System.Drawing.Size(996, 250);
            this.dgvCards.TabIndex = 6;
            this.dgvCards.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvCards_CellFormatting);
            // 
            // colCardId
            // 
            this.colCardId.DataPropertyName = "Id";
            this.colCardId.FillWeight = 45F;
            this.colCardId.HeaderText = "№";
            this.colCardId.Name = "colCardId";
            this.colCardId.ReadOnly = true;
            // 
            // colCardClient
            // 
            this.colCardClient.DataPropertyName = "ClientFullName";
            this.colCardClient.FillWeight = 160F;
            this.colCardClient.HeaderText = "Клиент";
            this.colCardClient.Name = "colCardClient";
            this.colCardClient.ReadOnly = true;
            // 
            // colCardService
            // 
            this.colCardService.DataPropertyName = "ServiceName";
            this.colCardService.FillWeight = 170F;
            this.colCardService.HeaderText = "Услуга";
            this.colCardService.Name = "colCardService";
            this.colCardService.ReadOnly = true;
            // 
            // colCardPurchase
            // 
            this.colCardPurchase.DataPropertyName = "PurchaseDateText";
            this.colCardPurchase.FillWeight = 90F;
            this.colCardPurchase.HeaderText = "Куплена";
            this.colCardPurchase.Name = "colCardPurchase";
            this.colCardPurchase.ReadOnly = true;
            // 
            // colCardUntil
            // 
            this.colCardUntil.DataPropertyName = "ValidUntilText";
            this.colCardUntil.FillWeight = 90F;
            this.colCardUntil.HeaderText = "Действует до";
            this.colCardUntil.Name = "colCardUntil";
            this.colCardUntil.ReadOnly = true;
            // 
            // colCardVisits
            // 
            this.colCardVisits.DataPropertyName = "VisitsText";
            this.colCardVisits.FillWeight = 90F;
            this.colCardVisits.HeaderText = "Посещения";
            this.colCardVisits.Name = "colCardVisits";
            this.colCardVisits.ReadOnly = true;
            // 
            // colCardCost
            // 
            this.colCardCost.DataPropertyName = "CostText";
            this.colCardCost.FillWeight = 90F;
            this.colCardCost.HeaderText = "Стоимость, руб.";
            this.colCardCost.Name = "colCardCost";
            this.colCardCost.ReadOnly = true;
            // 
            // colCardStatus
            // 
            this.colCardStatus.DataPropertyName = "StatusText";
            this.colCardStatus.FillWeight = 90F;
            this.colCardStatus.HeaderText = "Статус";
            this.colCardStatus.Name = "colCardStatus";
            this.colCardStatus.ReadOnly = true;
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblCount,
            this.lblStatus});
            this.statusStrip1.Location = new System.Drawing.Point(0, 618);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1020, 22);
            this.statusStrip1.TabIndex = 7;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // lblCount
            // 
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(109, 17);
            this.lblCount.Spring = true;
            this.lblCount.Text = "Всего карточек: 0";
            this.lblCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblStatus
            // 
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(46, 17);
            this.lblStatus.Text = "Готово";
            // 
            // SubscriptionCardsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1020, 640);
            this.Controls.Add(this.lblHeader);
            this.Controls.Add(this.dgvCards);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.btnExportCsv);
            this.Controls.Add(this.btnDeleteCard);
            this.Controls.Add(this.btnUseVisit);
            this.Controls.Add(this.grpSearch);
            this.Controls.Add(this.grpIssue);
            this.MinimumSize = new System.Drawing.Size(900, 560);
            this.Name = "SubscriptionCardsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Абонементы — карточки на посещение бассейна";
            this.grpIssue.ResumeLayout(false);
            this.grpIssue.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudVisits)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDays)).EndInit();
            this.grpSearch.ResumeLayout(false);
            this.grpSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCards)).EndInit();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}

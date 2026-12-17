namespace PoolSystem.Forms
{
    partial class SalesForm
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

        private System.Windows.Forms.GroupBox grpInput;
        private System.Windows.Forms.Label lblClient;
        private System.Windows.Forms.ComboBox cmbClient;
        private System.Windows.Forms.Label lblService;
        private System.Windows.Forms.ComboBox cmbService;
        private System.Windows.Forms.Label lblPreview;
        private System.Windows.Forms.Button btnSell;
        private System.Windows.Forms.Button btnDeleteSale;
        private System.Windows.Forms.Button btnReceipt;
        private System.Windows.Forms.GroupBox grpSearch;
        private System.Windows.Forms.Label lblClientPattern;
        private System.Windows.Forms.TextBox txtClientPattern;
        private System.Windows.Forms.Label lblServicePattern;
        private System.Windows.Forms.TextBox txtServicePattern;
        private System.Windows.Forms.CheckBox chkUsePeriod;
        private System.Windows.Forms.DateTimePicker dtpDateFrom;
        private System.Windows.Forms.DateTimePicker dtpDateTo;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Button btnSortDate;
        private System.Windows.Forms.Button btnSortAmount;
        private System.Windows.Forms.DataGridView dgvSales;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSaleDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSaleClient;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSaleCategory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSaleService;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSaleDiscount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSaleAmount;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblCount;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;

        private void InitializeComponent()
        {
            this.grpInput = new System.Windows.Forms.GroupBox();
            this.lblClient = new System.Windows.Forms.Label();
            this.cmbClient = new System.Windows.Forms.ComboBox();
            this.lblService = new System.Windows.Forms.Label();
            this.cmbService = new System.Windows.Forms.ComboBox();
            this.lblPreview = new System.Windows.Forms.Label();
            this.btnSell = new System.Windows.Forms.Button();
            this.btnDeleteSale = new System.Windows.Forms.Button();
            this.btnReceipt = new System.Windows.Forms.Button();
            this.grpSearch = new System.Windows.Forms.GroupBox();
            this.lblClientPattern = new System.Windows.Forms.Label();
            this.txtClientPattern = new System.Windows.Forms.TextBox();
            this.lblServicePattern = new System.Windows.Forms.Label();
            this.txtServicePattern = new System.Windows.Forms.TextBox();
            this.chkUsePeriod = new System.Windows.Forms.CheckBox();
            this.dtpDateFrom = new System.Windows.Forms.DateTimePicker();
            this.dtpDateTo = new System.Windows.Forms.DateTimePicker();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.btnSortDate = new System.Windows.Forms.Button();
            this.btnSortAmount = new System.Windows.Forms.Button();
            this.dgvSales = new System.Windows.Forms.DataGridView();
            this.colSaleDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSaleClient = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSaleCategory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSaleService = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSaleDiscount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSaleAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lblCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.grpInput.SuspendLayout();
            this.grpSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSales)).BeginInit();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpInput
            // 
            this.grpInput.Controls.Add(this.lblClient);
            this.grpInput.Controls.Add(this.cmbClient);
            this.grpInput.Controls.Add(this.lblService);
            this.grpInput.Controls.Add(this.cmbService);
            this.grpInput.Controls.Add(this.lblPreview);
            this.grpInput.Controls.Add(this.btnSell);
            this.grpInput.Controls.Add(this.btnDeleteSale);
            this.grpInput.Controls.Add(this.btnReceipt);
            this.grpInput.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.grpInput.Location = new System.Drawing.Point(12, 10);
            this.grpInput.Name = "grpInput";
            this.grpInput.Size = new System.Drawing.Size(460, 190);
            this.grpInput.TabIndex = 0;
            this.grpInput.TabStop = false;
            this.grpInput.Text = "Оформление продажи";
            // 
            // lblClient
            // 
            this.lblClient.Location = new System.Drawing.Point(16, 32);
            this.lblClient.Name = "lblClient";
            this.lblClient.Size = new System.Drawing.Size(130, 20);
            this.lblClient.TabIndex = 0;
            this.lblClient.Text = "Клиент:";
            this.lblClient.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbClient
            // 
            this.cmbClient.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbClient.FormattingEnabled = true;
            this.cmbClient.Location = new System.Drawing.Point(152, 29);
            this.cmbClient.Name = "cmbClient";
            this.cmbClient.Size = new System.Drawing.Size(292, 25);
            this.cmbClient.TabIndex = 1;
            this.cmbClient.SelectedIndexChanged += new System.EventHandler(this.cmbClient_SelectedIndexChanged);
            // 
            // lblService
            // 
            this.lblService.Location = new System.Drawing.Point(16, 66);
            this.lblService.Name = "lblService";
            this.lblService.Size = new System.Drawing.Size(130, 20);
            this.lblService.TabIndex = 2;
            this.lblService.Text = "Услуга:";
            this.lblService.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbService
            // 
            this.cmbService.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbService.FormattingEnabled = true;
            this.cmbService.Location = new System.Drawing.Point(152, 63);
            this.cmbService.Name = "cmbService";
            this.cmbService.Size = new System.Drawing.Size(292, 25);
            this.cmbService.TabIndex = 3;
            this.cmbService.SelectedIndexChanged += new System.EventHandler(this.cmbService_SelectedIndexChanged);
            // 
            // lblPreview
            // 
            this.lblPreview.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblPreview.ForeColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.lblPreview.Location = new System.Drawing.Point(16, 98);
            this.lblPreview.Name = "lblPreview";
            this.lblPreview.Size = new System.Drawing.Size(428, 22);
            this.lblPreview.TabIndex = 4;
            this.lblPreview.Text = "Итого: —";
            this.lblPreview.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnSell
            // 
            this.btnSell.BackColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.btnSell.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSell.FlatAppearance.BorderSize = 0;
            this.btnSell.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSell.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnSell.ForeColor = System.Drawing.Color.White;
            this.btnSell.Location = new System.Drawing.Point(16, 130);
            this.btnSell.Name = "btnSell";
            this.btnSell.Size = new System.Drawing.Size(150, 42);
            this.btnSell.TabIndex = 5;
            this.btnSell.Text = "Оформить продажу";
            this.btnSell.UseVisualStyleBackColor = false;
            this.btnSell.Click += new System.EventHandler(this.btnSell_Click);
            // 
            // btnDeleteSale
            // 
            this.btnDeleteSale.Location = new System.Drawing.Point(174, 130);
            this.btnDeleteSale.Name = "btnDeleteSale";
            this.btnDeleteSale.Size = new System.Drawing.Size(150, 42);
            this.btnDeleteSale.TabIndex = 6;
            this.btnDeleteSale.Text = "Отменить продажу";
            this.btnDeleteSale.Click += new System.EventHandler(this.btnDeleteSale_Click);
            // 
            // btnReceipt
            // 
            this.btnReceipt.Location = new System.Drawing.Point(332, 130);
            this.btnReceipt.Name = "btnReceipt";
            this.btnReceipt.Size = new System.Drawing.Size(112, 42);
            this.btnReceipt.TabIndex = 7;
            this.btnReceipt.Text = "Чек";
            this.btnReceipt.Click += new System.EventHandler(this.btnReceipt_Click);
            // 
            // grpSearch
            // 
            this.grpSearch.Controls.Add(this.lblClientPattern);
            this.grpSearch.Controls.Add(this.txtClientPattern);
            this.grpSearch.Controls.Add(this.lblServicePattern);
            this.grpSearch.Controls.Add(this.txtServicePattern);
            this.grpSearch.Controls.Add(this.chkUsePeriod);
            this.grpSearch.Controls.Add(this.dtpDateFrom);
            this.grpSearch.Controls.Add(this.dtpDateTo);
            this.grpSearch.Controls.Add(this.btnSearch);
            this.grpSearch.Controls.Add(this.btnReset);
            this.grpSearch.Controls.Add(this.btnRefresh);
            this.grpSearch.Controls.Add(this.btnExport);
            this.grpSearch.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.grpSearch.Location = new System.Drawing.Point(492, 10);
            this.grpSearch.Name = "grpSearch";
            this.grpSearch.Size = new System.Drawing.Size(516, 190);
            this.grpSearch.TabIndex = 7;
            this.grpSearch.TabStop = false;
            this.grpSearch.Text = "Поиск по журналу";
            // 
            // lblClientPattern
            // 
            this.lblClientPattern.Location = new System.Drawing.Point(16, 33);
            this.lblClientPattern.Name = "lblClientPattern";
            this.lblClientPattern.Size = new System.Drawing.Size(90, 20);
            this.lblClientPattern.TabIndex = 0;
            this.lblClientPattern.Text = "Клиент:";
            this.lblClientPattern.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtClientPattern
            // 
            this.txtClientPattern.Location = new System.Drawing.Point(110, 30);
            this.txtClientPattern.Name = "txtClientPattern";
            this.txtClientPattern.Size = new System.Drawing.Size(150, 25);
            this.txtClientPattern.TabIndex = 1;
            // 
            // lblServicePattern
            // 
            this.lblServicePattern.Location = new System.Drawing.Point(276, 33);
            this.lblServicePattern.Name = "lblServicePattern";
            this.lblServicePattern.Size = new System.Drawing.Size(90, 20);
            this.lblServicePattern.TabIndex = 2;
            this.lblServicePattern.Text = "Услуга:";
            this.lblServicePattern.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtServicePattern
            // 
            this.txtServicePattern.Location = new System.Drawing.Point(370, 30);
            this.txtServicePattern.Name = "txtServicePattern";
            this.txtServicePattern.Size = new System.Drawing.Size(130, 25);
            this.txtServicePattern.TabIndex = 3;
            // 
            // chkUsePeriod
            // 
            this.chkUsePeriod.AutoSize = true;
            this.chkUsePeriod.Checked = true;
            this.chkUsePeriod.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkUsePeriod.Location = new System.Drawing.Point(16, 71);
            this.chkUsePeriod.Name = "chkUsePeriod";
            this.chkUsePeriod.Size = new System.Drawing.Size(137, 21);
            this.chkUsePeriod.TabIndex = 4;
            this.chkUsePeriod.Text = "Ограничить период";
            this.chkUsePeriod.UseVisualStyleBackColor = true;
            // 
            // dtpDateFrom
            // 
            this.dtpDateFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDateFrom.Location = new System.Drawing.Point(160, 68);
            this.dtpDateFrom.Name = "dtpDateFrom";
            this.dtpDateFrom.Size = new System.Drawing.Size(105, 25);
            this.dtpDateFrom.TabIndex = 5;
            // 
            // dtpDateTo
            // 
            this.dtpDateTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDateTo.Location = new System.Drawing.Point(271, 68);
            this.dtpDateTo.Name = "dtpDateTo";
            this.dtpDateTo.Size = new System.Drawing.Size(105, 25);
            this.dtpDateTo.TabIndex = 6;
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(16, 110);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(110, 34);
            this.btnSearch.TabIndex = 7;
            this.btnSearch.Text = "Найти";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(140, 110);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(110, 34);
            this.btnReset.TabIndex = 8;
            this.btnReset.Text = "Сбросить";
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(16, 152);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(110, 34);
            this.btnRefresh.TabIndex = 30;
            this.btnRefresh.Text = "Обновить";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnExport
            // 
            this.btnExport.Location = new System.Drawing.Point(264, 110);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(200, 34);
            this.btnExport.TabIndex = 9;
            this.btnExport.Text = "Сохранить журнал в файл";
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // btnSortDate
            // 
            this.btnSortDate.Location = new System.Drawing.Point(492, 212);
            this.btnSortDate.Name = "btnSortDate";
            this.btnSortDate.Size = new System.Drawing.Size(150, 36);
            this.btnSortDate.TabIndex = 10;
            this.btnSortDate.Text = "Сортировать по дате";
            this.btnSortDate.Click += new System.EventHandler(this.btnSortDate_Click);
            // 
            // btnSortAmount
            // 
            this.btnSortAmount.Location = new System.Drawing.Point(652, 212);
            this.btnSortAmount.Name = "btnSortAmount";
            this.btnSortAmount.Size = new System.Drawing.Size(170, 36);
            this.btnSortAmount.TabIndex = 11;
            this.btnSortAmount.Text = "Сортировать по сумме";
            this.btnSortAmount.Click += new System.EventHandler(this.btnSortAmount_Click);
            // 
            // dgvSales
            // 
            this.dgvSales.AllowUserToAddRows = false;
            this.dgvSales.AllowUserToDeleteRows = false;
            this.dgvSales.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvSales.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSales.BackgroundColor = System.Drawing.Color.White;
            this.dgvSales.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSales.AutoGenerateColumns = false;
            this.dgvSales.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSaleDate,
            this.colSaleClient,
            this.colSaleCategory,
            this.colSaleService,
            this.colSaleDiscount,
            this.colSaleAmount});
            this.dgvSales.Location = new System.Drawing.Point(12, 260);
            this.dgvSales.Name = "dgvSales";
            this.dgvSales.ReadOnly = true;
            this.dgvSales.RowHeadersVisible = false;
            this.dgvSales.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSales.Size = new System.Drawing.Size(996, 320);
            this.dgvSales.TabIndex = 12;
            // 
            // colSaleDate
            // 
            this.colSaleDate.DataPropertyName = "DateText";
            this.colSaleDate.HeaderText = "Дата";
            this.colSaleDate.Name = "colSaleDate";
            this.colSaleDate.ReadOnly = true;
            // 
            // colSaleClient
            // 
            this.colSaleClient.DataPropertyName = "ClientFullName";
            this.colSaleClient.HeaderText = "Клиент";
            this.colSaleClient.Name = "colSaleClient";
            this.colSaleClient.ReadOnly = true;
            // 
            // colSaleCategory
            // 
            this.colSaleCategory.DataPropertyName = "ClientCategory";
            this.colSaleCategory.HeaderText = "Категория";
            this.colSaleCategory.Name = "colSaleCategory";
            this.colSaleCategory.ReadOnly = true;
            // 
            // colSaleService
            // 
            this.colSaleService.DataPropertyName = "ServiceName";
            this.colSaleService.HeaderText = "Услуга";
            this.colSaleService.Name = "colSaleService";
            this.colSaleService.ReadOnly = true;
            // 
            // colSaleDiscount
            // 
            this.colSaleDiscount.DataPropertyName = "DiscountText";
            this.colSaleDiscount.HeaderText = "Скидка";
            this.colSaleDiscount.Name = "colSaleDiscount";
            this.colSaleDiscount.ReadOnly = true;
            // 
            // colSaleAmount
            // 
            this.colSaleAmount.DataPropertyName = "FinalPriceText";
            this.colSaleAmount.HeaderText = "Сумма, руб.";
            this.colSaleAmount.Name = "colSaleAmount";
            this.colSaleAmount.ReadOnly = true;
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblCount,
            this.lblStatus});
            this.statusStrip1.Location = new System.Drawing.Point(0, 598);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1020, 22);
            this.statusStrip1.TabIndex = 13;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // lblCount
            // 
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(85, 17);
            this.lblCount.Spring = true;
            this.lblCount.Text = "Продаж: 0";
            this.lblCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblStatus
            // 
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(46, 17);
            this.lblStatus.Text = "Готово";
            // 
            // SalesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1020, 620);
            this.Controls.Add(this.dgvSales);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.btnSortAmount);
            this.Controls.Add(this.btnSortDate);
            this.Controls.Add(this.grpSearch);
            this.Controls.Add(this.grpInput);
            this.MinimumSize = new System.Drawing.Size(860, 540);
            this.Name = "SalesForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Продажи — журнал продаж бассейна";
            this.grpInput.ResumeLayout(false);
            this.grpSearch.ResumeLayout(false);
            this.grpSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSales)).EndInit();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}

namespace PoolSystem.Forms
{
    partial class ExpensesForm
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
        private System.Windows.Forms.Label lblPurpose;
        private System.Windows.Forms.TextBox txtPurpose;
        private System.Windows.Forms.Label lblAmount;
        private System.Windows.Forms.TextBox txtAmount;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.GroupBox grpSearch;
        private System.Windows.Forms.Label lblSearchPurpose;
        private System.Windows.Forms.TextBox txtSearchPurpose;
        private System.Windows.Forms.Label lblAmountFrom;
        private System.Windows.Forms.TextBox txtAmountFrom;
        private System.Windows.Forms.Label lblDateFrom;
        private System.Windows.Forms.DateTimePicker dtpDateFrom;
        private System.Windows.Forms.Label lblDateTo;
        private System.Windows.Forms.DateTimePicker dtpDateTo;
        private System.Windows.Forms.Label lblAmountTo;
        private System.Windows.Forms.TextBox txtAmountTo;
        private System.Windows.Forms.CheckBox chkUsePeriod;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnSortDate;
        private System.Windows.Forms.Button btnSortAmount;
        private System.Windows.Forms.DataGridView dgvExpenses;
        private System.Windows.Forms.DataGridViewTextBoxColumn colExpenseDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colExpensePurpose;
        private System.Windows.Forms.DataGridViewTextBoxColumn colExpenseAmount;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblCount;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;

        private void InitializeComponent()
        {
            this.grpInput = new System.Windows.Forms.GroupBox();
            this.lblPurpose = new System.Windows.Forms.Label();
            this.txtPurpose = new System.Windows.Forms.TextBox();
            this.lblAmount = new System.Windows.Forms.Label();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.grpSearch = new System.Windows.Forms.GroupBox();
            this.lblSearchPurpose = new System.Windows.Forms.Label();
            this.txtSearchPurpose = new System.Windows.Forms.TextBox();
            this.lblAmountFrom = new System.Windows.Forms.Label();
            this.txtAmountFrom = new System.Windows.Forms.TextBox();
            this.lblDateFrom = new System.Windows.Forms.Label();
            this.dtpDateFrom = new System.Windows.Forms.DateTimePicker();
            this.lblDateTo = new System.Windows.Forms.Label();
            this.dtpDateTo = new System.Windows.Forms.DateTimePicker();
            this.lblAmountTo = new System.Windows.Forms.Label();
            this.txtAmountTo = new System.Windows.Forms.TextBox();
            this.chkUsePeriod = new System.Windows.Forms.CheckBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnSortDate = new System.Windows.Forms.Button();
            this.btnSortAmount = new System.Windows.Forms.Button();
            this.dgvExpenses = new System.Windows.Forms.DataGridView();
            this.colExpenseDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colExpensePurpose = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colExpenseAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lblCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.grpInput.SuspendLayout();
            this.grpSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvExpenses)).BeginInit();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpInput
            // 
            this.grpInput.Controls.Add(this.lblPurpose);
            this.grpInput.Controls.Add(this.txtPurpose);
            this.grpInput.Controls.Add(this.lblAmount);
            this.grpInput.Controls.Add(this.txtAmount);
            this.grpInput.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.grpInput.Location = new System.Drawing.Point(12, 10);
            this.grpInput.Name = "grpInput";
            this.grpInput.Size = new System.Drawing.Size(460, 150);
            this.grpInput.TabIndex = 0;
            this.grpInput.TabStop = false;
            this.grpInput.Text = "Данные расхода";
            // 
            // lblPurpose
            // 
            this.lblPurpose.Location = new System.Drawing.Point(16, 32);
            this.lblPurpose.Name = "lblPurpose";
            this.lblPurpose.Size = new System.Drawing.Size(130, 20);
            this.lblPurpose.TabIndex = 0;
            this.lblPurpose.Text = "Назначение:";
            this.lblPurpose.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtPurpose
            // 
            this.txtPurpose.Location = new System.Drawing.Point(152, 29);
            this.txtPurpose.Name = "txtPurpose";
            this.txtPurpose.Size = new System.Drawing.Size(292, 25);
            this.txtPurpose.TabIndex = 1;
            // 
            // lblAmount
            // 
            this.lblAmount.Location = new System.Drawing.Point(16, 66);
            this.lblAmount.Name = "lblAmount";
            this.lblAmount.Size = new System.Drawing.Size(130, 20);
            this.lblAmount.TabIndex = 2;
            this.lblAmount.Text = "Сумма, руб.:";
            this.lblAmount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtAmount
            // 
            this.txtAmount.Location = new System.Drawing.Point(152, 63);
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.Size = new System.Drawing.Size(100, 25);
            this.txtAmount.TabIndex = 3;
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(12, 172);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(146, 36);
            this.btnAdd.TabIndex = 4;
            this.btnAdd.Text = "Добавить";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(168, 172);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(146, 36);
            this.btnUpdate.TabIndex = 5;
            this.btnUpdate.Text = "Сохранить изменения";
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(324, 172);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(146, 36);
            this.btnDelete.TabIndex = 6;
            this.btnDelete.Text = "Удалить";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // grpSearch
            // 
            this.grpSearch.Controls.Add(this.lblSearchPurpose);
            this.grpSearch.Controls.Add(this.txtSearchPurpose);
            this.grpSearch.Controls.Add(this.lblAmountFrom);
            this.grpSearch.Controls.Add(this.txtAmountFrom);
            this.grpSearch.Controls.Add(this.lblDateFrom);
            this.grpSearch.Controls.Add(this.dtpDateFrom);
            this.grpSearch.Controls.Add(this.lblDateTo);
            this.grpSearch.Controls.Add(this.dtpDateTo);
            this.grpSearch.Controls.Add(this.lblAmountTo);
            this.grpSearch.Controls.Add(this.txtAmountTo);
            this.grpSearch.Controls.Add(this.chkUsePeriod);
            this.grpSearch.Controls.Add(this.btnSearch);
            this.grpSearch.Controls.Add(this.btnReset);
            this.grpSearch.Controls.Add(this.btnRefresh);
            this.grpSearch.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.grpSearch.Location = new System.Drawing.Point(492, 10);
            this.grpSearch.Name = "grpSearch";
            this.grpSearch.Size = new System.Drawing.Size(516, 150);
            this.grpSearch.TabIndex = 7;
            this.grpSearch.TabStop = false;
            this.grpSearch.Text = "Поиск";
            // 
            // lblSearchPurpose
            // 
            this.lblSearchPurpose.Location = new System.Drawing.Point(16, 33);
            this.lblSearchPurpose.Name = "lblSearchPurpose";
            this.lblSearchPurpose.Size = new System.Drawing.Size(110, 20);
            this.lblSearchPurpose.TabIndex = 0;
            this.lblSearchPurpose.Text = "Назначение (часть):";
            this.lblSearchPurpose.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtSearchPurpose
            // 
            this.txtSearchPurpose.Location = new System.Drawing.Point(130, 30);
            this.txtSearchPurpose.Name = "txtSearchPurpose";
            this.txtSearchPurpose.Size = new System.Drawing.Size(150, 25);
            this.txtSearchPurpose.TabIndex = 1;
            // 
            // lblAmountFrom
            // 
            this.lblAmountFrom.Location = new System.Drawing.Point(296, 33);
            this.lblAmountFrom.Name = "lblAmountFrom";
            this.lblAmountFrom.Size = new System.Drawing.Size(80, 20);
            this.lblAmountFrom.TabIndex = 2;
            this.lblAmountFrom.Text = "Сумма от:";
            this.lblAmountFrom.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtAmountFrom
            // 
            this.txtAmountFrom.Location = new System.Drawing.Point(380, 30);
            this.txtAmountFrom.Name = "txtAmountFrom";
            this.txtAmountFrom.Size = new System.Drawing.Size(60, 25);
            this.txtAmountFrom.TabIndex = 3;
            // 
            // lblDateFrom
            // 
            this.lblDateFrom.Location = new System.Drawing.Point(16, 71);
            this.lblDateFrom.Name = "lblDateFrom";
            this.lblDateFrom.Size = new System.Drawing.Size(70, 20);
            this.lblDateFrom.TabIndex = 4;
            this.lblDateFrom.Text = "Дата от:";
            this.lblDateFrom.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dtpDateFrom
            // 
            this.dtpDateFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDateFrom.Location = new System.Drawing.Point(90, 68);
            this.dtpDateFrom.Name = "dtpDateFrom";
            this.dtpDateFrom.Size = new System.Drawing.Size(105, 25);
            this.dtpDateFrom.TabIndex = 5;
            // 
            // lblDateTo
            // 
            this.lblDateTo.Location = new System.Drawing.Point(201, 71);
            this.lblDateTo.Name = "lblDateTo";
            this.lblDateTo.Size = new System.Drawing.Size(25, 20);
            this.lblDateTo.TabIndex = 6;
            this.lblDateTo.Text = "до:";
            this.lblDateTo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dtpDateTo
            // 
            this.dtpDateTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDateTo.Location = new System.Drawing.Point(230, 68);
            this.dtpDateTo.Name = "dtpDateTo";
            this.dtpDateTo.Size = new System.Drawing.Size(105, 25);
            this.dtpDateTo.TabIndex = 7;
            // 
            // lblAmountTo
            // 
            this.lblAmountTo.Location = new System.Drawing.Point(296, 71);
            this.lblAmountTo.Name = "lblAmountTo";
            this.lblAmountTo.Size = new System.Drawing.Size(80, 20);
            this.lblAmountTo.TabIndex = 8;
            this.lblAmountTo.Text = "Сумма до:";
            this.lblAmountTo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtAmountTo
            // 
            this.txtAmountTo.Location = new System.Drawing.Point(380, 68);
            this.txtAmountTo.Name = "txtAmountTo";
            this.txtAmountTo.Size = new System.Drawing.Size(60, 25);
            this.txtAmountTo.TabIndex = 9;
            // 
            // chkUsePeriod
            // 
            this.chkUsePeriod.AutoSize = true;
            this.chkUsePeriod.Location = new System.Drawing.Point(16, 110);
            this.chkUsePeriod.Name = "chkUsePeriod";
            this.chkUsePeriod.Size = new System.Drawing.Size(137, 21);
            this.chkUsePeriod.TabIndex = 10;
            this.chkUsePeriod.Text = "Ограничить период";
            this.chkUsePeriod.UseVisualStyleBackColor = true;
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(170, 106);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(110, 32);
            this.btnSearch.TabIndex = 11;
            this.btnSearch.Text = "Найти";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(290, 106);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(110, 32);
            this.btnReset.TabIndex = 12;
            this.btnReset.Text = "Сбросить";
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(406, 106);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(106, 32);
            this.btnRefresh.TabIndex = 30;
            this.btnRefresh.Text = "Обновить";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnSortDate
            // 
            this.btnSortDate.Location = new System.Drawing.Point(492, 172);
            this.btnSortDate.Name = "btnSortDate";
            this.btnSortDate.Size = new System.Drawing.Size(150, 36);
            this.btnSortDate.TabIndex = 13;
            this.btnSortDate.Text = "Сортировать по дате";
            this.btnSortDate.Click += new System.EventHandler(this.btnSortDate_Click);
            // 
            // btnSortAmount
            // 
            this.btnSortAmount.Location = new System.Drawing.Point(652, 172);
            this.btnSortAmount.Name = "btnSortAmount";
            this.btnSortAmount.Size = new System.Drawing.Size(170, 36);
            this.btnSortAmount.TabIndex = 14;
            this.btnSortAmount.Text = "Сортировать по сумме";
            this.btnSortAmount.Click += new System.EventHandler(this.btnSortAmount_Click);
            // 
            // dgvExpenses
            // 
            this.dgvExpenses.AllowUserToAddRows = false;
            this.dgvExpenses.AllowUserToDeleteRows = false;
            this.dgvExpenses.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvExpenses.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvExpenses.BackgroundColor = System.Drawing.Color.White;
            this.dgvExpenses.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvExpenses.AutoGenerateColumns = false;
            this.dgvExpenses.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colExpenseDate,
            this.colExpensePurpose,
            this.colExpenseAmount});
            this.dgvExpenses.Location = new System.Drawing.Point(12, 220);
            this.dgvExpenses.Name = "dgvExpenses";
            this.dgvExpenses.ReadOnly = true;
            this.dgvExpenses.RowHeadersVisible = false;
            this.dgvExpenses.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvExpenses.Size = new System.Drawing.Size(996, 340);
            this.dgvExpenses.TabIndex = 15;
            this.dgvExpenses.SelectionChanged += new System.EventHandler(this.dgvExpenses_SelectionChanged);
            // 
            // colExpenseDate
            // 
            this.colExpenseDate.DataPropertyName = "DateText";
            this.colExpenseDate.HeaderText = "Дата";
            this.colExpenseDate.Name = "colExpenseDate";
            this.colExpenseDate.ReadOnly = true;
            // 
            // colExpensePurpose
            // 
            this.colExpensePurpose.DataPropertyName = "Purpose";
            this.colExpensePurpose.HeaderText = "Назначение расхода";
            this.colExpensePurpose.Name = "colExpensePurpose";
            this.colExpensePurpose.ReadOnly = true;
            // 
            // colExpenseAmount
            // 
            this.colExpenseAmount.DataPropertyName = "AmountText";
            this.colExpenseAmount.HeaderText = "Сумма, руб.";
            this.colExpenseAmount.Name = "colExpenseAmount";
            this.colExpenseAmount.ReadOnly = true;
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblCount,
            this.lblStatus});
            this.statusStrip1.Location = new System.Drawing.Point(0, 588);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1020, 22);
            this.statusStrip1.TabIndex = 16;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // lblCount
            // 
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(118, 17);
            this.lblCount.Spring = true;
            this.lblCount.Text = "Всего расходов: 0";
            this.lblCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblStatus
            // 
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(46, 17);
            this.lblStatus.Text = "Готово";
            // 
            // ExpensesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1020, 610);
            this.Controls.Add(this.dgvExpenses);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.btnSortAmount);
            this.Controls.Add(this.btnSortDate);
            this.Controls.Add(this.grpSearch);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.grpInput);
            this.MinimumSize = new System.Drawing.Size(860, 520);
            this.Name = "ExpensesForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Расходы — затраты бассейна";
            this.grpInput.ResumeLayout(false);
            this.grpInput.PerformLayout();
            this.grpSearch.ResumeLayout(false);
            this.grpSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvExpenses)).EndInit();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}

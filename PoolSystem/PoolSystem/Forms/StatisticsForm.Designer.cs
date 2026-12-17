namespace PoolSystem.Forms
{
    partial class StatisticsForm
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
        private System.Windows.Forms.Label lblPeriod;
        private System.Windows.Forms.ComboBox cmbPeriod;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnExportCsv;
        private System.Windows.Forms.Label lblGenerated;
        private System.Windows.Forms.GroupBox grpKpi;
        private System.Windows.Forms.Label lblRevenueName;
        private System.Windows.Forms.Label lblRevenueValue;
        private System.Windows.Forms.Label lblExpensesName;
        private System.Windows.Forms.Label lblExpensesValue;
        private System.Windows.Forms.Label lblProfitName;
        private System.Windows.Forms.Label lblProfitValue;
        private System.Windows.Forms.Label lblProfitabilityName;
        private System.Windows.Forms.Label lblProfitabilityValue;
        private System.Windows.Forms.Label lblSalesCountName;
        private System.Windows.Forms.Label lblSalesCountValue;
        private System.Windows.Forms.Label lblAverageCheckName;
        private System.Windows.Forms.Label lblAverageCheckValue;
        private System.Windows.Forms.Label lblDiscountsName;
        private System.Windows.Forms.Label lblDiscountsValue;
        private System.Windows.Forms.Label lblActiveCardsName;
        private System.Windows.Forms.Label lblActiveCardsValue;
        private System.Windows.Forms.Label lblNote;
        private DoubleBufferedPanel pnlBar;
        private DoubleBufferedPanel pnlPie;
        private System.Windows.Forms.DataGridView dgvTopClients;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTopClient;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTopSalesCount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTopTotal;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblCount;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;

        private void InitializeComponent()
        {
            this.lblHeader = new System.Windows.Forms.Label();
            this.lblPeriod = new System.Windows.Forms.Label();
            this.cmbPeriod = new System.Windows.Forms.ComboBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnExportCsv = new System.Windows.Forms.Button();
            this.lblGenerated = new System.Windows.Forms.Label();
            this.grpKpi = new System.Windows.Forms.GroupBox();
            this.lblRevenueName = new System.Windows.Forms.Label();
            this.lblRevenueValue = new System.Windows.Forms.Label();
            this.lblExpensesName = new System.Windows.Forms.Label();
            this.lblExpensesValue = new System.Windows.Forms.Label();
            this.lblProfitName = new System.Windows.Forms.Label();
            this.lblProfitValue = new System.Windows.Forms.Label();
            this.lblProfitabilityName = new System.Windows.Forms.Label();
            this.lblProfitabilityValue = new System.Windows.Forms.Label();
            this.lblSalesCountName = new System.Windows.Forms.Label();
            this.lblSalesCountValue = new System.Windows.Forms.Label();
            this.lblAverageCheckName = new System.Windows.Forms.Label();
            this.lblAverageCheckValue = new System.Windows.Forms.Label();
            this.lblDiscountsName = new System.Windows.Forms.Label();
            this.lblDiscountsValue = new System.Windows.Forms.Label();
            this.lblActiveCardsName = new System.Windows.Forms.Label();
            this.lblActiveCardsValue = new System.Windows.Forms.Label();
            this.lblNote = new System.Windows.Forms.Label();
            this.pnlBar = new DoubleBufferedPanel();
            this.pnlPie = new DoubleBufferedPanel();
            this.dgvTopClients = new System.Windows.Forms.DataGridView();
            this.colTopClient = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTopSalesCount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTopTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lblCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.grpKpi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopClients)).BeginInit();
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
            this.lblHeader.Text = "Статистика и диаграммы";
            // 
            // lblPeriod
            // 
            this.lblPeriod.Location = new System.Drawing.Point(12, 49);
            this.lblPeriod.Name = "lblPeriod";
            this.lblPeriod.Size = new System.Drawing.Size(60, 20);
            this.lblPeriod.TabIndex = 1;
            this.lblPeriod.Text = "Период:";
            this.lblPeriod.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbPeriod
            // 
            this.cmbPeriod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPeriod.FormattingEnabled = true;
            this.cmbPeriod.Location = new System.Drawing.Point(76, 46);
            this.cmbPeriod.Name = "cmbPeriod";
            this.cmbPeriod.Size = new System.Drawing.Size(170, 25);
            this.cmbPeriod.TabIndex = 2;
            this.cmbPeriod.SelectedIndexChanged += new System.EventHandler(this.cmbPeriod_SelectedIndexChanged);
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(258, 44);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(150, 34);
            this.btnRefresh.TabIndex = 3;
            this.btnRefresh.Text = "Пересчитать";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnExportCsv
            // 
            this.btnExportCsv.Location = new System.Drawing.Point(420, 44);
            this.btnExportCsv.Name = "btnExportCsv";
            this.btnExportCsv.Size = new System.Drawing.Size(200, 34);
            this.btnExportCsv.TabIndex = 4;
            this.btnExportCsv.Text = "Выгрузить в CSV (Excel)";
            this.btnExportCsv.Click += new System.EventHandler(this.btnExportCsv_Click);
            // 
            // lblGenerated
            // 
            this.lblGenerated.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblGenerated.ForeColor = System.Drawing.Color.FromArgb(102, 120, 117);
            this.lblGenerated.Location = new System.Drawing.Point(640, 52);
            this.lblGenerated.Name = "lblGenerated";
            this.lblGenerated.Size = new System.Drawing.Size(368, 20);
            this.lblGenerated.TabIndex = 5;
            this.lblGenerated.Text = "Данные актуальны на: —";
            this.lblGenerated.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // grpKpi
            // 
            this.grpKpi.Controls.Add(this.lblRevenueName);
            this.grpKpi.Controls.Add(this.lblRevenueValue);
            this.grpKpi.Controls.Add(this.lblExpensesName);
            this.grpKpi.Controls.Add(this.lblExpensesValue);
            this.grpKpi.Controls.Add(this.lblProfitName);
            this.grpKpi.Controls.Add(this.lblProfitValue);
            this.grpKpi.Controls.Add(this.lblProfitabilityName);
            this.grpKpi.Controls.Add(this.lblProfitabilityValue);
            this.grpKpi.Controls.Add(this.lblSalesCountName);
            this.grpKpi.Controls.Add(this.lblSalesCountValue);
            this.grpKpi.Controls.Add(this.lblAverageCheckName);
            this.grpKpi.Controls.Add(this.lblAverageCheckValue);
            this.grpKpi.Controls.Add(this.lblDiscountsName);
            this.grpKpi.Controls.Add(this.lblDiscountsValue);
            this.grpKpi.Controls.Add(this.lblActiveCardsName);
            this.grpKpi.Controls.Add(this.lblActiveCardsValue);
            this.grpKpi.Controls.Add(this.lblNote);
            this.grpKpi.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.grpKpi.Location = new System.Drawing.Point(12, 90);
            this.grpKpi.Name = "grpKpi";
            this.grpKpi.Size = new System.Drawing.Size(250, 470);
            this.grpKpi.TabIndex = 6;
            this.grpKpi.TabStop = false;
            this.grpKpi.Text = "Ключевые показатели";
            // 
            // lblRevenueName
            // 
            this.lblRevenueName.Location = new System.Drawing.Point(16, 36);
            this.lblRevenueName.Name = "lblRevenueName";
            this.lblRevenueName.Size = new System.Drawing.Size(100, 22);
            this.lblRevenueName.TabIndex = 0;
            this.lblRevenueName.Text = "Выручка:";
            this.lblRevenueName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblRevenueValue
            // 
            this.lblRevenueValue.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblRevenueValue.Location = new System.Drawing.Point(118, 36);
            this.lblRevenueValue.Name = "lblRevenueValue";
            this.lblRevenueValue.Size = new System.Drawing.Size(116, 22);
            this.lblRevenueValue.TabIndex = 1;
            this.lblRevenueValue.Text = "0.00";
            this.lblRevenueValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblExpensesName
            // 
            this.lblExpensesName.Location = new System.Drawing.Point(16, 66);
            this.lblExpensesName.Name = "lblExpensesName";
            this.lblExpensesName.Size = new System.Drawing.Size(100, 22);
            this.lblExpensesName.TabIndex = 2;
            this.lblExpensesName.Text = "Расходы:";
            this.lblExpensesName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblExpensesValue
            // 
            this.lblExpensesValue.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblExpensesValue.Location = new System.Drawing.Point(118, 66);
            this.lblExpensesValue.Name = "lblExpensesValue";
            this.lblExpensesValue.Size = new System.Drawing.Size(116, 22);
            this.lblExpensesValue.TabIndex = 3;
            this.lblExpensesValue.Text = "0.00";
            this.lblExpensesValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblProfitName
            // 
            this.lblProfitName.Location = new System.Drawing.Point(16, 96);
            this.lblProfitName.Name = "lblProfitName";
            this.lblProfitName.Size = new System.Drawing.Size(100, 22);
            this.lblProfitName.TabIndex = 4;
            this.lblProfitName.Text = "Прибыль:";
            this.lblProfitName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblProfitValue
            // 
            this.lblProfitValue.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblProfitValue.Location = new System.Drawing.Point(118, 96);
            this.lblProfitValue.Name = "lblProfitValue";
            this.lblProfitValue.Size = new System.Drawing.Size(116, 22);
            this.lblProfitValue.TabIndex = 5;
            this.lblProfitValue.Text = "0.00";
            this.lblProfitValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblProfitabilityName
            // 
            this.lblProfitabilityName.Location = new System.Drawing.Point(16, 126);
            this.lblProfitabilityName.Name = "lblProfitabilityName";
            this.lblProfitabilityName.Size = new System.Drawing.Size(100, 22);
            this.lblProfitabilityName.TabIndex = 6;
            this.lblProfitabilityName.Text = "Рентабельность:";
            this.lblProfitabilityName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblProfitabilityValue
            // 
            this.lblProfitabilityValue.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblProfitabilityValue.Location = new System.Drawing.Point(118, 126);
            this.lblProfitabilityValue.Name = "lblProfitabilityValue";
            this.lblProfitabilityValue.Size = new System.Drawing.Size(116, 22);
            this.lblProfitabilityValue.TabIndex = 7;
            this.lblProfitabilityValue.Text = "0.0 %";
            this.lblProfitabilityValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblSalesCountName
            // 
            this.lblSalesCountName.Location = new System.Drawing.Point(16, 156);
            this.lblSalesCountName.Name = "lblSalesCountName";
            this.lblSalesCountName.Size = new System.Drawing.Size(100, 22);
            this.lblSalesCountName.TabIndex = 8;
            this.lblSalesCountName.Text = "Продаж:";
            this.lblSalesCountName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSalesCountValue
            // 
            this.lblSalesCountValue.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblSalesCountValue.Location = new System.Drawing.Point(118, 156);
            this.lblSalesCountValue.Name = "lblSalesCountValue";
            this.lblSalesCountValue.Size = new System.Drawing.Size(116, 22);
            this.lblSalesCountValue.TabIndex = 9;
            this.lblSalesCountValue.Text = "0";
            this.lblSalesCountValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblAverageCheckName
            // 
            this.lblAverageCheckName.Location = new System.Drawing.Point(16, 186);
            this.lblAverageCheckName.Name = "lblAverageCheckName";
            this.lblAverageCheckName.Size = new System.Drawing.Size(100, 22);
            this.lblAverageCheckName.TabIndex = 10;
            this.lblAverageCheckName.Text = "Средний чек:";
            this.lblAverageCheckName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblAverageCheckValue
            // 
            this.lblAverageCheckValue.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblAverageCheckValue.Location = new System.Drawing.Point(118, 186);
            this.lblAverageCheckValue.Name = "lblAverageCheckValue";
            this.lblAverageCheckValue.Size = new System.Drawing.Size(116, 22);
            this.lblAverageCheckValue.TabIndex = 11;
            this.lblAverageCheckValue.Text = "0.00";
            this.lblAverageCheckValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblDiscountsName
            // 
            this.lblDiscountsName.Location = new System.Drawing.Point(16, 216);
            this.lblDiscountsName.Name = "lblDiscountsName";
            this.lblDiscountsName.Size = new System.Drawing.Size(100, 22);
            this.lblDiscountsName.TabIndex = 12;
            this.lblDiscountsName.Text = "Скидки:";
            this.lblDiscountsName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDiscountsValue
            // 
            this.lblDiscountsValue.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblDiscountsValue.Location = new System.Drawing.Point(118, 216);
            this.lblDiscountsValue.Name = "lblDiscountsValue";
            this.lblDiscountsValue.Size = new System.Drawing.Size(116, 22);
            this.lblDiscountsValue.TabIndex = 13;
            this.lblDiscountsValue.Text = "0.00";
            this.lblDiscountsValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblActiveCardsName
            // 
            this.lblActiveCardsName.Location = new System.Drawing.Point(16, 246);
            this.lblActiveCardsName.Name = "lblActiveCardsName";
            this.lblActiveCardsName.Size = new System.Drawing.Size(100, 22);
            this.lblActiveCardsName.TabIndex = 14;
            this.lblActiveCardsName.Text = "Активных карточек:";
            this.lblActiveCardsName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblActiveCardsValue
            // 
            this.lblActiveCardsValue.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblActiveCardsValue.Location = new System.Drawing.Point(118, 246);
            this.lblActiveCardsValue.Name = "lblActiveCardsValue";
            this.lblActiveCardsValue.Size = new System.Drawing.Size(116, 22);
            this.lblActiveCardsValue.TabIndex = 15;
            this.lblActiveCardsValue.Text = "0";
            this.lblActiveCardsValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblNote
            // 
            this.lblNote.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblNote.ForeColor = System.Drawing.Color.FromArgb(102, 120, 117);
            this.lblNote.Location = new System.Drawing.Point(16, 290);
            this.lblNote.Name = "lblNote";
            this.lblNote.Size = new System.Drawing.Size(218, 160);
            this.lblNote.TabIndex = 16;
            this.lblNote.Text = "Показатели рассчитываются по продажам и расходам за выбранный период. Значения вычисляются классом FinancialCalculator, отбор за период — классом DataQuery.";
            // 
            // pnlBar
            // 
            this.pnlBar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlBar.Location = new System.Drawing.Point(274, 90);
            this.pnlBar.Name = "pnlBar";
            this.pnlBar.Size = new System.Drawing.Size(364, 300);
            this.pnlBar.TabIndex = 7;
            this.pnlBar.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlBar_Paint);
            // 
            // pnlPie
            // 
            this.pnlPie.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlPie.Location = new System.Drawing.Point(648, 90);
            this.pnlPie.Name = "pnlPie";
            this.pnlPie.Size = new System.Drawing.Size(360, 300);
            this.pnlPie.TabIndex = 8;
            this.pnlPie.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlPie_Paint);
            // 
            // dgvTopClients
            // 
            this.dgvTopClients.AllowUserToAddRows = false;
            this.dgvTopClients.AllowUserToDeleteRows = false;
            this.dgvTopClients.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvTopClients.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTopClients.BackgroundColor = System.Drawing.Color.White;
            this.dgvTopClients.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTopClients.AutoGenerateColumns = false;
            this.dgvTopClients.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTopClient,
            this.colTopSalesCount,
            this.colTopTotal});
            this.dgvTopClients.Location = new System.Drawing.Point(274, 400);
            this.dgvTopClients.Name = "dgvTopClients";
            this.dgvTopClients.ReadOnly = true;
            this.dgvTopClients.RowHeadersVisible = false;
            this.dgvTopClients.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTopClients.Size = new System.Drawing.Size(734, 160);
            this.dgvTopClients.TabIndex = 9;
            // 
            // colTopClient
            // 
            this.colTopClient.DataPropertyName = "ClientFullName";
            this.colTopClient.FillWeight = 200F;
            this.colTopClient.HeaderText = "Клиент";
            this.colTopClient.Name = "colTopClient";
            this.colTopClient.ReadOnly = true;
            // 
            // colTopSalesCount
            // 
            this.colTopSalesCount.DataPropertyName = "SalesCount";
            this.colTopSalesCount.FillWeight = 80F;
            this.colTopSalesCount.HeaderText = "Продаж";
            this.colTopSalesCount.Name = "colTopSalesCount";
            this.colTopSalesCount.ReadOnly = true;
            // 
            // colTopTotal
            // 
            this.colTopTotal.DataPropertyName = "TotalText";
            this.colTopTotal.FillWeight = 100F;
            this.colTopTotal.HeaderText = "Сумма, руб.";
            this.colTopTotal.Name = "colTopTotal";
            this.colTopTotal.ReadOnly = true;
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblCount,
            this.lblStatus});
            this.statusStrip1.Location = new System.Drawing.Point(0, 618);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1020, 22);
            this.statusStrip1.TabIndex = 10;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // lblCount
            // 
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(109, 17);
            this.lblCount.Spring = true;
            this.lblCount.Text = "Продаж в периоде: 0";
            this.lblCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblStatus
            // 
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(46, 17);
            this.lblStatus.Text = "Готово";
            // 
            // StatisticsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1020, 640);
            this.Controls.Add(this.lblHeader);
            this.Controls.Add(this.grpKpi);
            this.Controls.Add(this.pnlPie);
            this.Controls.Add(this.pnlBar);
            this.Controls.Add(this.dgvTopClients);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.btnExportCsv);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.cmbPeriod);
            this.Controls.Add(this.lblPeriod);
            this.Controls.Add(this.lblGenerated);
            this.MinimumSize = new System.Drawing.Size(900, 560);
            this.Name = "StatisticsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Статистика — экономические показатели и диаграммы";
            this.grpKpi.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopClients)).EndInit();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}

namespace PoolSystem.Forms
{
    partial class ReportsForm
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

        private System.Windows.Forms.Label lblStart;
        private System.Windows.Forms.DateTimePicker dtpStart;
        private System.Windows.Forms.Label lblEnd;
        private System.Windows.Forms.DateTimePicker dtpEnd;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.GroupBox grpIndicators;
        private System.Windows.Forms.Label lblRevenueCaption;
        private System.Windows.Forms.Label lblRevenueValue;
        private System.Windows.Forms.Label lblExpensesCaption;
        private System.Windows.Forms.Label lblExpensesValue;
        private System.Windows.Forms.Label lblProfitCaption;
        private System.Windows.Forms.Label lblProfitValue;
        private System.Windows.Forms.Label lblProfitabilityCaption;
        private System.Windows.Forms.Label lblProfitabilityValue;
        private System.Windows.Forms.Label lblSalesCountCaption;
        private System.Windows.Forms.Label lblSalesCountValue;
        private System.Windows.Forms.Label lblAvgCheckCaption;
        private System.Windows.Forms.Label lblAvgCheckValue;
        private System.Windows.Forms.Label lblDiscountsCaption;
        private System.Windows.Forms.Label lblDiscountsValue;
        private System.Windows.Forms.Label lblTopServiceCaption;
        private System.Windows.Forms.Label lblTopServiceValue;
        private System.Windows.Forms.DataGridView dgvReportDetails;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReportDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReportClient;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReportService;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReportAmount;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblCount;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;

        private void InitializeComponent()
        {
            this.lblStart = new System.Windows.Forms.Label();
            this.dtpStart = new System.Windows.Forms.DateTimePicker();
            this.lblEnd = new System.Windows.Forms.Label();
            this.dtpEnd = new System.Windows.Forms.DateTimePicker();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.grpIndicators = new System.Windows.Forms.GroupBox();
            this.lblRevenueCaption = new System.Windows.Forms.Label();
            this.lblRevenueValue = new System.Windows.Forms.Label();
            this.lblExpensesCaption = new System.Windows.Forms.Label();
            this.lblExpensesValue = new System.Windows.Forms.Label();
            this.lblProfitCaption = new System.Windows.Forms.Label();
            this.lblProfitValue = new System.Windows.Forms.Label();
            this.lblProfitabilityCaption = new System.Windows.Forms.Label();
            this.lblProfitabilityValue = new System.Windows.Forms.Label();
            this.lblSalesCountCaption = new System.Windows.Forms.Label();
            this.lblSalesCountValue = new System.Windows.Forms.Label();
            this.lblAvgCheckCaption = new System.Windows.Forms.Label();
            this.lblAvgCheckValue = new System.Windows.Forms.Label();
            this.lblDiscountsCaption = new System.Windows.Forms.Label();
            this.lblDiscountsValue = new System.Windows.Forms.Label();
            this.lblTopServiceCaption = new System.Windows.Forms.Label();
            this.lblTopServiceValue = new System.Windows.Forms.Label();
            this.dgvReportDetails = new System.Windows.Forms.DataGridView();
            this.colReportDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReportClient = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReportService = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReportAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lblCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.grpIndicators.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReportDetails)).BeginInit();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblStart
            // 
            this.lblStart.Location = new System.Drawing.Point(12, 17);
            this.lblStart.Name = "lblStart";
            this.lblStart.Size = new System.Drawing.Size(80, 20);
            this.lblStart.TabIndex = 0;
            this.lblStart.Text = "Период от:";
            this.lblStart.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dtpStart
            // 
            this.dtpStart.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpStart.Location = new System.Drawing.Point(96, 14);
            this.dtpStart.Name = "dtpStart";
            this.dtpStart.Size = new System.Drawing.Size(105, 25);
            this.dtpStart.TabIndex = 1;
            // 
            // lblEnd
            // 
            this.lblEnd.Location = new System.Drawing.Point(209, 17);
            this.lblEnd.Name = "lblEnd";
            this.lblEnd.Size = new System.Drawing.Size(26, 20);
            this.lblEnd.TabIndex = 2;
            this.lblEnd.Text = "до:";
            this.lblEnd.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dtpEnd
            // 
            this.dtpEnd.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpEnd.Location = new System.Drawing.Point(239, 14);
            this.dtpEnd.Name = "dtpEnd";
            this.dtpEnd.Size = new System.Drawing.Size(105, 25);
            this.dtpEnd.TabIndex = 3;
            // 
            // btnCalculate
            // 
            this.btnCalculate.BackColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.btnCalculate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCalculate.FlatAppearance.BorderSize = 0;
            this.btnCalculate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalculate.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnCalculate.ForeColor = System.Drawing.Color.White;
            this.btnCalculate.Location = new System.Drawing.Point(360, 12);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(130, 30);
            this.btnCalculate.TabIndex = 4;
            this.btnCalculate.Text = "Рассчитать";
            this.btnCalculate.UseVisualStyleBackColor = false;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // btnExport
            // 
            this.btnExport.Location = new System.Drawing.Point(502, 12);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(200, 30);
            this.btnExport.TabIndex = 5;
            this.btnExport.Text = "Сохранить отчет в файл...";
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // grpIndicators
            // 
            this.grpIndicators.Controls.Add(this.lblRevenueCaption);
            this.grpIndicators.Controls.Add(this.lblRevenueValue);
            this.grpIndicators.Controls.Add(this.lblExpensesCaption);
            this.grpIndicators.Controls.Add(this.lblExpensesValue);
            this.grpIndicators.Controls.Add(this.lblProfitCaption);
            this.grpIndicators.Controls.Add(this.lblProfitValue);
            this.grpIndicators.Controls.Add(this.lblProfitabilityCaption);
            this.grpIndicators.Controls.Add(this.lblProfitabilityValue);
            this.grpIndicators.Controls.Add(this.lblSalesCountCaption);
            this.grpIndicators.Controls.Add(this.lblSalesCountValue);
            this.grpIndicators.Controls.Add(this.lblAvgCheckCaption);
            this.grpIndicators.Controls.Add(this.lblAvgCheckValue);
            this.grpIndicators.Controls.Add(this.lblDiscountsCaption);
            this.grpIndicators.Controls.Add(this.lblDiscountsValue);
            this.grpIndicators.Controls.Add(this.lblTopServiceCaption);
            this.grpIndicators.Controls.Add(this.lblTopServiceValue);
            this.grpIndicators.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.grpIndicators.Location = new System.Drawing.Point(12, 60);
            this.grpIndicators.Name = "grpIndicators";
            this.grpIndicators.Size = new System.Drawing.Size(420, 330);
            this.grpIndicators.TabIndex = 6;
            this.grpIndicators.TabStop = false;
            this.grpIndicators.Text = "Экономические показатели";
            // 
            // lblRevenueCaption
            // 
            this.lblRevenueCaption.Location = new System.Drawing.Point(16, 32);
            this.lblRevenueCaption.Name = "lblRevenueCaption";
            this.lblRevenueCaption.Size = new System.Drawing.Size(190, 20);
            this.lblRevenueCaption.TabIndex = 0;
            this.lblRevenueCaption.Text = "Выручка от продаж:";
            this.lblRevenueCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblRevenueValue
            // 
            this.lblRevenueValue.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblRevenueValue.ForeColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.lblRevenueValue.Location = new System.Drawing.Point(210, 32);
            this.lblRevenueValue.Name = "lblRevenueValue";
            this.lblRevenueValue.Size = new System.Drawing.Size(194, 20);
            this.lblRevenueValue.TabIndex = 1;
            this.lblRevenueValue.Text = "—";
            this.lblRevenueValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblExpensesCaption
            // 
            this.lblExpensesCaption.Location = new System.Drawing.Point(16, 62);
            this.lblExpensesCaption.Name = "lblExpensesCaption";
            this.lblExpensesCaption.Size = new System.Drawing.Size(190, 20);
            this.lblExpensesCaption.TabIndex = 2;
            this.lblExpensesCaption.Text = "Расходы:";
            this.lblExpensesCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblExpensesValue
            // 
            this.lblExpensesValue.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblExpensesValue.ForeColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.lblExpensesValue.Location = new System.Drawing.Point(210, 62);
            this.lblExpensesValue.Name = "lblExpensesValue";
            this.lblExpensesValue.Size = new System.Drawing.Size(194, 20);
            this.lblExpensesValue.TabIndex = 3;
            this.lblExpensesValue.Text = "—";
            this.lblExpensesValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblProfitCaption
            // 
            this.lblProfitCaption.Location = new System.Drawing.Point(16, 92);
            this.lblProfitCaption.Name = "lblProfitCaption";
            this.lblProfitCaption.Size = new System.Drawing.Size(190, 20);
            this.lblProfitCaption.TabIndex = 4;
            this.lblProfitCaption.Text = "Прибыль:";
            this.lblProfitCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblProfitValue
            // 
            this.lblProfitValue.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblProfitValue.ForeColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.lblProfitValue.Location = new System.Drawing.Point(210, 92);
            this.lblProfitValue.Name = "lblProfitValue";
            this.lblProfitValue.Size = new System.Drawing.Size(194, 20);
            this.lblProfitValue.TabIndex = 5;
            this.lblProfitValue.Text = "—";
            this.lblProfitValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblProfitabilityCaption
            // 
            this.lblProfitabilityCaption.Location = new System.Drawing.Point(16, 122);
            this.lblProfitabilityCaption.Name = "lblProfitabilityCaption";
            this.lblProfitabilityCaption.Size = new System.Drawing.Size(190, 20);
            this.lblProfitabilityCaption.TabIndex = 6;
            this.lblProfitabilityCaption.Text = "Рентабельность:";
            this.lblProfitabilityCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblProfitabilityValue
            // 
            this.lblProfitabilityValue.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblProfitabilityValue.ForeColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.lblProfitabilityValue.Location = new System.Drawing.Point(210, 122);
            this.lblProfitabilityValue.Name = "lblProfitabilityValue";
            this.lblProfitabilityValue.Size = new System.Drawing.Size(194, 20);
            this.lblProfitabilityValue.TabIndex = 7;
            this.lblProfitabilityValue.Text = "—";
            this.lblProfitabilityValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSalesCountCaption
            // 
            this.lblSalesCountCaption.Location = new System.Drawing.Point(16, 152);
            this.lblSalesCountCaption.Name = "lblSalesCountCaption";
            this.lblSalesCountCaption.Size = new System.Drawing.Size(190, 20);
            this.lblSalesCountCaption.TabIndex = 8;
            this.lblSalesCountCaption.Text = "Количество продаж:";
            this.lblSalesCountCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSalesCountValue
            // 
            this.lblSalesCountValue.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblSalesCountValue.ForeColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.lblSalesCountValue.Location = new System.Drawing.Point(210, 152);
            this.lblSalesCountValue.Name = "lblSalesCountValue";
            this.lblSalesCountValue.Size = new System.Drawing.Size(194, 20);
            this.lblSalesCountValue.TabIndex = 9;
            this.lblSalesCountValue.Text = "—";
            this.lblSalesCountValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblAvgCheckCaption
            // 
            this.lblAvgCheckCaption.Location = new System.Drawing.Point(16, 182);
            this.lblAvgCheckCaption.Name = "lblAvgCheckCaption";
            this.lblAvgCheckCaption.Size = new System.Drawing.Size(190, 20);
            this.lblAvgCheckCaption.TabIndex = 10;
            this.lblAvgCheckCaption.Text = "Средний чек:";
            this.lblAvgCheckCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblAvgCheckValue
            // 
            this.lblAvgCheckValue.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblAvgCheckValue.ForeColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.lblAvgCheckValue.Location = new System.Drawing.Point(210, 182);
            this.lblAvgCheckValue.Name = "lblAvgCheckValue";
            this.lblAvgCheckValue.Size = new System.Drawing.Size(194, 20);
            this.lblAvgCheckValue.TabIndex = 11;
            this.lblAvgCheckValue.Text = "—";
            this.lblAvgCheckValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDiscountsCaption
            // 
            this.lblDiscountsCaption.Location = new System.Drawing.Point(16, 212);
            this.lblDiscountsCaption.Name = "lblDiscountsCaption";
            this.lblDiscountsCaption.Size = new System.Drawing.Size(190, 20);
            this.lblDiscountsCaption.TabIndex = 12;
            this.lblDiscountsCaption.Text = "Сумма предоставленных скидок:";
            this.lblDiscountsCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDiscountsValue
            // 
            this.lblDiscountsValue.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblDiscountsValue.ForeColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.lblDiscountsValue.Location = new System.Drawing.Point(210, 212);
            this.lblDiscountsValue.Name = "lblDiscountsValue";
            this.lblDiscountsValue.Size = new System.Drawing.Size(194, 20);
            this.lblDiscountsValue.TabIndex = 13;
            this.lblDiscountsValue.Text = "—";
            this.lblDiscountsValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTopServiceCaption
            // 
            this.lblTopServiceCaption.Location = new System.Drawing.Point(16, 252);
            this.lblTopServiceCaption.Name = "lblTopServiceCaption";
            this.lblTopServiceCaption.Size = new System.Drawing.Size(388, 20);
            this.lblTopServiceCaption.TabIndex = 14;
            this.lblTopServiceCaption.Text = "Самая доходная услуга:";
            this.lblTopServiceCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTopServiceValue
            // 
            this.lblTopServiceValue.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblTopServiceValue.ForeColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.lblTopServiceValue.Location = new System.Drawing.Point(16, 276);
            this.lblTopServiceValue.Name = "lblTopServiceValue";
            this.lblTopServiceValue.Size = new System.Drawing.Size(388, 40);
            this.lblTopServiceValue.TabIndex = 15;
            this.lblTopServiceValue.Text = "—";
            this.lblTopServiceValue.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            // 
            // dgvReportDetails
            // 
            this.dgvReportDetails.AllowUserToAddRows = false;
            this.dgvReportDetails.AllowUserToDeleteRows = false;
            this.dgvReportDetails.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvReportDetails.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReportDetails.BackgroundColor = System.Drawing.Color.White;
            this.dgvReportDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReportDetails.AutoGenerateColumns = false;
            this.dgvReportDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colReportDate,
            this.colReportClient,
            this.colReportService,
            this.colReportAmount});
            this.dgvReportDetails.Location = new System.Drawing.Point(444, 60);
            this.dgvReportDetails.Name = "dgvReportDetails";
            this.dgvReportDetails.ReadOnly = true;
            this.dgvReportDetails.RowHeadersVisible = false;
            this.dgvReportDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvReportDetails.Size = new System.Drawing.Size(564, 330);
            this.dgvReportDetails.TabIndex = 16;
            // 
            // colReportDate
            // 
            this.colReportDate.DataPropertyName = "DateText";
            this.colReportDate.HeaderText = "Дата";
            this.colReportDate.Name = "colReportDate";
            this.colReportDate.ReadOnly = true;
            // 
            // colReportClient
            // 
            this.colReportClient.DataPropertyName = "ClientFullName";
            this.colReportClient.HeaderText = "Клиент";
            this.colReportClient.Name = "colReportClient";
            this.colReportClient.ReadOnly = true;
            // 
            // colReportService
            // 
            this.colReportService.DataPropertyName = "ServiceName";
            this.colReportService.HeaderText = "Услуга";
            this.colReportService.Name = "colReportService";
            this.colReportService.ReadOnly = true;
            // 
            // colReportAmount
            // 
            this.colReportAmount.DataPropertyName = "FinalPriceText";
            this.colReportAmount.HeaderText = "Сумма, руб.";
            this.colReportAmount.Name = "colReportAmount";
            this.colReportAmount.ReadOnly = true;
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblCount,
            this.lblStatus});
            this.statusStrip1.Location = new System.Drawing.Point(0, 398);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1020, 22);
            this.statusStrip1.TabIndex = 17;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // lblCount
            // 
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(90, 17);
            this.lblCount.Spring = true;
            this.lblCount.Text = "Период: —";
            this.lblCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblStatus
            // 
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(46, 17);
            this.lblStatus.Text = "Готово";
            // 
            // ReportsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1020, 420);
            this.Controls.Add(this.dgvReportDetails);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.grpIndicators);
            this.Controls.Add(this.btnExport);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.dtpEnd);
            this.Controls.Add(this.lblEnd);
            this.Controls.Add(this.dtpStart);
            this.Controls.Add(this.lblStart);
            this.MinimumSize = new System.Drawing.Size(900, 480);
            this.Name = "ReportsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Экономические показатели — отчет за период";
            this.grpIndicators.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReportDetails)).EndInit();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}

using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using PoolSystem.Analytics;
using PoolSystem.Data;
using PoolSystem.Exceptions;
using PoolSystem.Models;

namespace PoolSystem.Forms
{
    /// <summary>
    /// Модуль «Продажи»: оформление продаж услуг, ведение журнала продаж,
    /// поиск по параметрам, сортировка и выгрузка журнала в текстовый файл.
    /// </summary>
    public partial class SalesForm : Form
    {
        // Отображаемый список (результат поиска или сортировки)
        private List<Sale> _visibleSales = new List<Sale>();

        /// <summary>
        /// Конструктор окна «Продажи».
        /// </summary>
        public SalesForm()
        {
            InitializeComponent();
            FillSelectors();
            _visibleSales = DataQuery.SortSalesByDate(DataManager.Data.Sales);
            RefreshGrid();

            // Суммы продаж отображаются зеленым цветом с знаком «+» (визуальный стиль журнала)
            dgvSales.CellFormatting += dgvSales_CellFormatting;
            this.Activated += ModuleForm_Activated;
        }

        /// <summary>
        /// Окраска колонки суммы: продажи выделяются зеленым цветом,
        /// значение дополняется знаком «+» для наглядности журнала.
        /// </summary>
        private void dgvSales_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.Value == null || e.ColumnIndex < 0 || e.ColumnIndex >= dgvSales.Columns.Count)
            {
                return;
            }

            if (dgvSales.Columns[e.ColumnIndex].DataPropertyName == "FinalPriceText")
            {
                e.Value = "+" + e.Value;
                e.CellStyle.ForeColor = Color.FromArgb(0, 110, 60);
                e.CellStyle.SelectionForeColor = Color.FromArgb(0, 110, 60);
            }
        }

        // ==================== Инициализация элементов ====================

        /// <summary>Заполняет списки клиентов и услуг для оформления продажи.</summary>
        private void FillSelectors()
        {
            cmbClient.DataSource = new List<Client>(DataManager.Data.Clients);
            cmbClient.DisplayMember = "FullName";

            cmbService.DataSource = new List<Service>(DataManager.Data.Services);
            cmbService.DisplayMember = "Name";

            if (cmbClient.Items.Count > 0)
            {
                cmbClient.SelectedIndex = 0;
            }
            if (cmbService.Items.Count > 0)
            {
                cmbService.SelectedIndex = 0;
            }

            UpdateSalePreview();
        }

        /// <summary>Показывает предварительный расчет суммы со скидкой клиента.</summary>
        private void cmbClient_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateSalePreview();
        }

        /// <summary>Показывает предварительный расчет суммы со скидкой клиента.</summary>
        private void cmbService_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateSalePreview();
        }

        /// <summary>Рассчитывает и отображает итоговую сумму продажи.</summary>
        private void UpdateSalePreview()
        {
            Client client = cmbClient.SelectedItem as Client;
            Service service = cmbService.SelectedItem as Service;

            if (client == null || service == null)
            {
                lblPreview.Text = "Итого: —";
                return;
            }

            decimal discount = client.GetDiscount();
            decimal total = Math.Round(service.BasePrice * (1m - discount), 2);

            lblPreview.Text = "Итого: " + total.ToString("0.00") + " руб. (скидка " +
                              (discount * 100m).ToString("0") + " % — " + client.Category + ")";
        }

        // ==================== Оформление и отмена продаж ====================

        /// <summary>Оформляет продажу выбранной услуги выбранному клиенту.</summary>
        private void btnSell_Click(object sender, EventArgs e)
        {
            Client client = cmbClient.SelectedItem as Client;
            Service service = cmbService.SelectedItem as Service;

            if (client == null || service == null)
            {
                ShowWarning("Следует выбрать клиента и услугу.");
                return;
            }

            try
            {
                Sale sale = new Sale(client, service, DateTime.Now);
                DataManager.Data.Sales.Add(sale);
                DataManager.Save();

                RefreshGrid();
                SetStatus("Продажа оформлена: " + sale.ClientFullName + " — " + sale.ServiceName +
                          " на сумму " + sale.FinalPrice.ToString("0.00") + " руб.");

                if (MessageBox.Show(this,
                        "Продажа оформлена. Напечатать чек для посетителя?",
                        "Подтверждение действия",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    OpenReceipt(sale);
                }
            }
            catch (ArgumentNullException ex)
            {
                ShowWarning(ex.Message);
            }
            catch (PoolDataException ex)
            {
                ShowError(ex.Message);
            }
        }

        /// <summary>Открывает окно чека по указанной продаже.</summary>
        private void OpenReceipt(Sale sale)
        {
            int number = DataManager.Data.Sales.IndexOf(sale) + 1;
            using (ReceiptForm form = new ReceiptForm(sale, number))
            {
                form.ShowDialog(this);
            }
        }

        /// <summary>Формирует чек по выбранной в журнале продаже (повторная печать).</summary>
        private void btnReceipt_Click(object sender, EventArgs e)
        {
            Sale selected = GetSelectedSale();
            if (selected == null)
            {
                ShowWarning("Следует выбрать продажу в таблице.");
                return;
            }

            OpenReceipt(selected);
        }

        /// <summary>Отменяет выбранную продажу (с подтверждением).</summary>
        private void btnDeleteSale_Click(object sender, EventArgs e)
        {
            Sale selected = GetSelectedSale();
            if (selected == null)
            {
                ShowWarning("Следует выбрать продажу в таблице.");
                return;
            }

            if (!Confirm("Вы действительно хотите отменить продажу «" + selected + "»?"))
            {
                return;
            }

            try
            {
                DataManager.Data.Sales.Remove(selected);
                DataManager.Save();

                RefreshGrid();
                SetStatus("Продажа отменена.");
            }
            catch (PoolDataException ex)
            {
                ShowError(ex.Message);
            }
        }

        /// <summary>Возвращает продажу, выбранную в таблице, либо null.</summary>
        private Sale GetSelectedSale()
        {
            int index = dgvSales.CurrentRow != null ? dgvSales.CurrentRow.Index : -1;

            if (index < 0 || index >= _visibleSales.Count)
            {
                return null;
            }

            return _visibleSales[index];
        }

        /// <summary>Автоматически обновляет данные при возврате фокуса в окно.</summary>
        private void ModuleForm_Activated(object sender, EventArgs e)
        {
            ReloadData();
        }

        /// <summary>Кнопка «Обновить»: перечитывает данные и повторяет текущий поиск.</summary>
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            ReloadData();
            SetStatus("Данные обновлены из файла данных.");
        }

        /// <summary>
        /// Перечитывает данные из памяти: обновляет списки клиентов и услуг,
        /// повторяет текущий поиск и обновляет журнал продаж. Вызывается
        /// кнопкой «Обновить» и автоматически при активации окна.
        /// </summary>
        private void ReloadData()
        {
            string clientName = cmbClient.Text;
            string serviceName = cmbService.Text;

            FillSelectors();

            // восстанавливаем выбор пользователя, если элемент еще существует
            foreach (Client client in DataManager.Data.Clients)
            {
                if (client.FullName == clientName)
                {
                    cmbClient.SelectedItem = client;
                    break;
                }
            }
            foreach (Service service in DataManager.Data.Services)
            {
                if (service.Name == serviceName)
                {
                    cmbService.SelectedItem = service;
                    break;
                }
            }

            DateTime? dateFrom = chkUsePeriod.Checked ? dtpDateFrom.Value.Date : (DateTime?)null;
            DateTime? dateTo = chkUsePeriod.Checked ? dtpDateTo.Value.Date : (DateTime?)null;

            _visibleSales = DataQuery.SearchSales(
                DataManager.Data.Sales,
                txtClientPattern.Text,
                txtServicePattern.Text,
                dateFrom,
                dateTo);

            RefreshGrid();
        }

        // ==================== Поиск и сортировка ====================

        /// <summary>Выполняет поиск продаж по клиенту, услуге и периоду.</summary>
        private void btnSearch_Click(object sender, EventArgs e)
        {
            DateTime? dateFrom = chkUsePeriod.Checked ? dtpDateFrom.Value.Date : (DateTime?)null;
            DateTime? dateTo = chkUsePeriod.Checked ? dtpDateTo.Value.Date : (DateTime?)null;

            _visibleSales = DataQuery.SearchSales(
                DataManager.Data.Sales,
                txtClientPattern.Text,
                txtServicePattern.Text,
                dateFrom,
                dateTo);

            RefreshGrid();
            SetStatus("Результат поиска: " + _visibleSales.Count + " зап.");
        }

        /// <summary>Сбрасывает условия поиска и показывает весь журнал.</summary>
        private void btnReset_Click(object sender, EventArgs e)
        {
            txtClientPattern.Clear();
            txtServicePattern.Clear();
            chkUsePeriod.Checked = true;
            dtpDateFrom.Value = DateTime.Today.AddDays(-30);
            dtpDateTo.Value = DateTime.Today;

            _visibleSales = DataQuery.SortSalesByDate(DataManager.Data.Sales);
            RefreshGrid();
            SetStatus("Поиск сброшен, отображается весь журнал.");
        }

        /// <summary>Сортирует продажи по дате.</summary>
        private void btnSortDate_Click(object sender, EventArgs e)
        {
            _visibleSales = DataQuery.SortSalesByDate(_visibleSales);
            RefreshGrid();
            SetStatus("Отсортировано по дате (сначала новые).");
        }

        /// <summary>Сортирует продажи по сумме.</summary>
        private void btnSortAmount_Click(object sender, EventArgs e)
        {
            _visibleSales = DataQuery.SortSalesByAmount(_visibleSales);
            RefreshGrid();
            SetStatus("Отсортировано по сумме (по убыванию).");
        }

        // ==================== Выгрузка журнала в файл ====================

        /// <summary>Сохраняет журнал продаж в текстовый файл по запросу пользователя.</summary>
        private void btnExport_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Title = "Сохранить журнал продаж";
                dialog.Filter = "Текстовый файл (*.txt)|*.txt|Все файлы (*.*)|*.*";
                dialog.FileName = "sales_journal.txt";

                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    string text = TextReportBuilder.BuildSalesJournal(_visibleSales);
                    File.WriteAllText(dialog.FileName, text, Encoding.UTF8);

                    SetStatus("Журнал продаж сохранен: " + dialog.FileName);
                    MessageBox.Show(this, "Журнал продаж сохранен в файл.", "Сообщение",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (IOException ex)
                {
                    ShowError("Ошибка записи файла: " + ex.Message);
                }
                catch (UnauthorizedAccessException ex)
                {
                    ShowError("Нет прав на запись в файл: " + ex.Message);
                }
            }
        }

        // ==================== Отображение таблицы ====================

        /// <summary>Обновляет таблицу журнала продаж и итоговый счетчик.</summary>
        private void RefreshGrid()
        {
            var view = new List<object>();
            decimal total = 0m;

            foreach (Sale sale in _visibleSales)
            {
                total += sale.FinalPrice;

                view.Add(new
                {
                    DateText = sale.Date.ToString("dd.MM.yyyy HH:mm"),
                    ClientFullName = sale.ClientFullName,
                    ClientCategory = sale.ClientCategory,
                    ServiceName = sale.ServiceName,
                    DiscountText = (sale.DiscountRate * 100m).ToString("0") + " %",
                    FinalPriceText = sale.FinalPrice.ToString("0.00")
                });
            }

            dgvSales.DataSource = null;
            dgvSales.DataSource = view;

            lblCount.Text = "Продаж: " + _visibleSales.Count +
                            " | Сумма: " + total.ToString("0.00") + " руб.";
        }

        // ==================== Вспомогательные методы ====================

        private bool Confirm(string message)
        {
            return MessageBox.Show(this, message, "Подтверждение действия",
                       MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        private void SetStatus(string message)
        {
            lblStatus.Text = message;
        }

        private void ShowWarning(string message)
        {
            lblStatus.Text = "Проверьте введенные данные";
            MessageBox.Show(this, message, "Предупреждение",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void ShowError(string message)
        {
            lblStatus.Text = "Ошибка выполнения операции";
            MessageBox.Show(this, message, "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}

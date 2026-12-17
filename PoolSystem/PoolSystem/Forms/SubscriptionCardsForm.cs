using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using PoolSystem.Analytics;
using PoolSystem.Data;
using PoolSystem.Exceptions;
using PoolSystem.Models;

namespace PoolSystem.Forms
{
    /// <summary>
    /// Модуль «Абонементы»: оформление абонементных карточек, контроль
    /// посещений (кнопка «Отметить посещение»), поиск по клиенту и статусу,
    /// сортировка по дате оформления, остатку посещений и клиенту,
    /// выгрузка списка карточек в CSV-файл.
    /// </summary>
    public partial class SubscriptionCardsForm : Form
    {
        // Отображаемый список (результат поиска или сортировки)
        private List<SubscriptionCard> _visibleCards = new List<SubscriptionCard>();

        /// <summary>
        /// Конструктор окна «Абонементы».
        /// </summary>
        public SubscriptionCardsForm()
        {
            InitializeComponent();
            FillCombos();
            FillStatusFilter();
            _visibleCards = new List<SubscriptionCard>(SubscriptionStore.Cards);
            RefreshGrid();
            this.Activated += ModuleForm_Activated;
        }

        // ==================== Справочники и отображение ====================

        /// <summary>Заполняет списки клиентов и услуг из основных данных.</summary>
        private void FillCombos()
        {
            cmbClient.DisplayMember = "FullName";
            cmbClient.Items.Clear();
            foreach (Client client in DataManager.Data.Clients)
            {
                cmbClient.Items.Add(client);
            }
            if (cmbClient.Items.Count > 0)
            {
                cmbClient.SelectedIndex = 0;
            }

            cmbService.DisplayMember = "Name";
            cmbService.Items.Clear();
            foreach (Service service in DataManager.Data.Services)
            {
                cmbService.Items.Add(service);
            }
            if (cmbService.Items.Count > 0)
            {
                cmbService.SelectedIndex = 0;
            }

            UpdateCostPreview();
        }

        /// <summary>Заполняет список состояний карточек для фильтра поиска.</summary>
        private void FillStatusFilter()
        {
            cmbSearchStatus.Items.AddRange(new object[]
            {
                SubscriptionStore.AnyStatus,
                SubscriptionStore.ActiveStatus,
                SubscriptionStore.ExhaustedStatus,
                SubscriptionStore.ExpiredStatus
            });
            cmbSearchStatus.SelectedIndex = 0;
        }

        /// <summary>Показывает стоимость выбранной услуги в поле «Стоимость».</summary>
        private void cmbService_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateCostPreview();
        }

        /// <summary>Обновляет предварительный расчет стоимости карточки.</summary>
        private void UpdateCostPreview()
        {
            Service service = cmbService.SelectedItem as Service;
            decimal cost = service == null ? 0m : service.BasePrice;
            txtCost.Text = cost.ToString("0.00");
        }

        /// <summary>Обновляет таблицу карточек и счетчик записей.</summary>
        private void RefreshGrid()
        {
            var view = new List<object>();

            foreach (SubscriptionCard card in _visibleCards)
            {
                view.Add(new
                {
                    Id = card.Id,
                    ClientFullName = card.ClientFullName,
                    ServiceName = card.ServiceName,
                    PurchaseDateText = card.PurchaseDate.ToString("dd.MM.yyyy"),
                    ValidUntilText = card.ValidUntil.ToString("dd.MM.yyyy"),
                    VisitsText = card.VisitsText,
                    CostText = card.Cost.ToString("0.00"),
                    StatusText = card.StatusText
                });
            }

            dgvCards.DataSource = null;
            dgvCards.DataSource = view;

            lblCount.Text = "Всего карточек: " + SubscriptionStore.Cards.Count +
                            " | Отображено: " + _visibleCards.Count;
        }

        /// <summary>Возвращает карточку, выбранную в таблице (или null).</summary>
        private SubscriptionCard GetSelectedCard()
        {
            int index = dgvCards.CurrentRow != null ? dgvCards.CurrentRow.Index : -1;

            if (index < 0 || index >= _visibleCards.Count)
            {
                return null;
            }

            return _visibleCards[index];
        }

        /// <summary>Окрашивает состояние карточки в соответствии со статусом.</summary>
        private void dgvCards_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Value == null)
            {
                return;
            }

            if (dgvCards.Columns[e.ColumnIndex].DataPropertyName != "StatusText")
            {
                return;
            }

            Color statusColor;
            switch (e.Value as string)
            {
                case "Активна":
                    statusColor = Color.FromArgb(0, 110, 60);
                    break;
                case "Исчерпана":
                    statusColor = Color.FromArgb(191, 96, 0);
                    break;
                case "Истекла":
                    statusColor = Color.FromArgb(178, 34, 34);
                    break;
                default:
                    return;
            }
            e.CellStyle.ForeColor = statusColor;
            e.CellStyle.SelectionForeColor = statusColor;
        }

        // ==================== Оформление, посещение, удаление ====================

        /// <summary>Оформляет новую абонементную карточку.</summary>
        private void btnIssue_Click(object sender, EventArgs e)
        {
            Client client = cmbClient.SelectedItem as Client;
            if (client == null)
            {
                ShowWarning("Следует выбрать клиента.");
                return;
            }

            Service service = cmbService.SelectedItem as Service;
            if (service == null)
            {
                ShowWarning("Следует выбрать услугу.");
                return;
            }

            try
            {
                SubscriptionCard card = SubscriptionStore.Add(
                    client.FullName, service.Name,
                    (int)nudVisits.Value, (int)nudDays.Value, service.BasePrice);

                AuditLogger.Log("Оформлена абонементная карточка",
                    "№" + card.Id + " — " + card.ClientFullName + " — " + card.ServiceName);

                _visibleCards = new List<SubscriptionCard>(SubscriptionStore.Cards);
                RefreshGrid();
                SetStatus("Карточка оформлена: №" + card.Id + ", " + card.ClientFullName);
            }
            catch (ArgumentException ex)
            {
                ShowWarning(ex.Message);
            }
            catch (PoolDataException ex)
            {
                ShowError(ex.Message);
            }
        }

        /// <summary>Отмечает одно посещение по выбранной карточке.</summary>
        private void btnUseVisit_Click(object sender, EventArgs e)
        {
            SubscriptionCard card = GetSelectedCard();
            if (card == null)
            {
                ShowWarning("Следует выбрать карточку в таблице.");
                return;
            }

            try
            {
                SubscriptionStore.UseVisit(card.Id);

                AuditLogger.Log("Отмечено посещение по карточке",
                    "№" + card.Id + " — " + card.ClientFullName);

                RefreshGrid();
                SetStatus(card.RemainingVisits == -1
                    ? "Посещение отмечено (карточка безлимитная)."
                    : "Посещение отмечено. Осталось посещений: " + card.RemainingVisits);
            }
            catch (InvalidOperationException ex)
            {
                ShowWarning(ex.Message);
            }
            catch (PoolDataException ex)
            {
                ShowError(ex.Message);
            }
        }

        /// <summary>Удаляет выбранную карточку с подтверждением.</summary>
        private void btnDeleteCard_Click(object sender, EventArgs e)
        {
            SubscriptionCard card = GetSelectedCard();
            if (card == null)
            {
                ShowWarning("Следует выбрать карточку в таблице.");
                return;
            }

            if (!Confirm("Удалить карточку №" + card.Id + " («" + card.ClientFullName +
                         "»)? Действие необратимо."))
            {
                return;
            }

            try
            {
                SubscriptionStore.Remove(card.Id);

                AuditLogger.Log("Удалена абонементная карточка",
                    "№" + card.Id + " — " + card.ClientFullName);

                _visibleCards = new List<SubscriptionCard>(SubscriptionStore.Cards);
                RefreshGrid();
                SetStatus("Карточка удалена: №" + card.Id);
            }
            catch (PoolDataException ex)
            {
                ShowError(ex.Message);
            }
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
        /// повторяет текущий поиск и обновляет таблицу карточек. Вызывается
        /// кнопкой «Обновить» и автоматически при активации окна.
        /// </summary>
        private void ReloadData()
        {
            string clientName = cmbClient.Text;
            string serviceName = cmbService.Text;

            FillCombos();

            // восстанавливаем выбор пользователя, если элемент еще существует
            foreach (object item in cmbClient.Items)
            {
                Client client = item as Client;
                if (client != null && client.FullName == clientName)
                {
                    cmbClient.SelectedItem = item;
                    break;
                }
            }
            foreach (object item in cmbService.Items)
            {
                Service service = item as Service;
                if (service != null && service.Name == serviceName)
                {
                    cmbService.SelectedItem = item;
                    break;
                }
            }

            _visibleCards = SubscriptionStore.Search(
                SubscriptionStore.Cards,
                txtSearchClient.Text,
                cmbSearchStatus.SelectedItem as string ?? SubscriptionStore.AnyStatus);

            RefreshGrid();
        }

        // ==================== Поиск и сортировка ====================

        /// <summary>Выполняет поиск карточек по ФИО клиента и статусу.</summary>
        private void btnSearch_Click(object sender, EventArgs e)
        {
            _visibleCards = SubscriptionStore.Search(
                SubscriptionStore.Cards,
                txtSearchClient.Text,
                cmbSearchStatus.SelectedItem as string ?? SubscriptionStore.AnyStatus);

            RefreshGrid();
            SetStatus("Результат поиска: " + _visibleCards.Count + " зап.");
        }

        /// <summary>Сбрасывает поиск и показывает все карточки.</summary>
        private void btnReset_Click(object sender, EventArgs e)
        {
            txtSearchClient.Clear();
            cmbSearchStatus.SelectedIndex = 0;
            _visibleCards = new List<SubscriptionCard>(SubscriptionStore.Cards);

            RefreshGrid();
            SetStatus("Поиск сброшен, отображаются все карточки.");
        }

        /// <summary>Сортирует карточки по дате оформления (сначала новые).</summary>
        private void btnSortDate_Click(object sender, EventArgs e)
        {
            _visibleCards = SubscriptionStore.SortByPurchaseDate(SubscriptionStore.Cards);
            RefreshGrid();
            SetStatus("Отсортировано по дате оформления (сначала новые).");
        }

        /// <summary>Сортирует карточки по остатку посещений (сначала заканчивающиеся).</summary>
        private void btnSortRemaining_Click(object sender, EventArgs e)
        {
            _visibleCards = SubscriptionStore.SortByRemainingVisits(SubscriptionStore.Cards);
            RefreshGrid();
            SetStatus("Отсортировано по остатку посещений.");
        }

        /// <summary>Сортирует карточки по ФИО клиента.</summary>
        private void btnSortClient_Click(object sender, EventArgs e)
        {
            _visibleCards = SubscriptionStore.SortByClient(SubscriptionStore.Cards);
            RefreshGrid();
            SetStatus("Отсортировано по клиенту (по алфавиту).");
        }

        // ==================== Выгрузка в CSV ====================

        /// <summary>Выгружает отображаемый список карточек в CSV-файл.</summary>
        private void btnExportCsv_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Title = "Выгрузка карточек в CSV";
                dialog.Filter = "Текст CSV (*.csv)|*.csv";
                dialog.FileName = "subscription_cards.csv";

                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    IEnumerable<string[]> rows = _visibleCards.Select(card => new[]
                    {
                        card.Id.ToString(),
                        card.ClientFullName,
                        card.ServiceName,
                        card.PurchaseDate.ToString("dd.MM.yyyy"),
                        card.ValidUntil.ToString("dd.MM.yyyy"),
                        card.VisitsText,
                        card.Cost.ToString("0.00"),
                        card.StatusText
                    });

                    CsvExporter.Export(dialog.FileName,
                        new[] { "№", "Клиент", "Услуга", "Куплена", "Действует до",
                                 "Посещения", "Стоимость, руб.", "Статус" },
                        rows);

                    AuditLogger.Log("Выгрузка карточек в CSV", Path.GetFileName(dialog.FileName));
                    SetStatus("Выгружено в файл: " + Path.GetFileName(dialog.FileName));
                }
                catch (PoolDataException ex)
                {
                    ShowError(ex.Message);
                }
            }
        }

        // ==================== Служебные сообщения ====================

        /// <summary>Показывает сообщение об успешной операции в строке состояния.</summary>
        private void SetStatus(string message)
        {
            lblStatus.Text = message;
        }

        /// <summary>Запрашивает подтверждение необратимого действия.</summary>
        private bool Confirm(string message)
        {
            return MessageBox.Show(this, message, "Подтверждение действия",
                       MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        /// <summary>Показывает предупреждение о проверке введенных данных.</summary>
        private void ShowWarning(string message)
        {
            lblStatus.Text = "Проверьте введенные данные";
            MessageBox.Show(this, message, "Предупреждение",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        /// <summary>Показывает сообщение об ошибке выполнения операции.</summary>
        private void ShowError(string message)
        {
            lblStatus.Text = "Ошибка выполнения операции";
            MessageBox.Show(this, message, "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}

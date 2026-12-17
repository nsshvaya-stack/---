using System;
using System.Collections.Generic;
using System.Windows.Forms;
using PoolSystem.Analytics;
using PoolSystem.Data;
using PoolSystem.Exceptions;
using PoolSystem.Models;

namespace PoolSystem.Forms
{
    /// <summary>
    /// Модуль «Клиенты»: ведение справочника клиентов бассейна —
    /// просмотр, добавление, редактирование, удаление, поиск и сортировка.
    /// </summary>
    public partial class ClientsForm : Form
    {
        private const string AllCategories = "Все категории";

        // Отображаемый список (результат поиска или сортировки)
        private List<Client> _visibleClients = new List<Client>();

        /// <summary>
        /// Конструктор окна «Клиенты».
        /// </summary>
        public ClientsForm()
        {
            InitializeComponent();
            FillCategories();
            _visibleClients = new List<Client>(DataManager.Data.Clients);
            RefreshGrid();
            this.Activated += ModuleForm_Activated;
        }

        // ==================== Справочники и отображение ====================

        /// <summary>Заполняет списки категорий клиента.</summary>
        private void FillCategories()
        {
            cmbCategory.Items.AddRange(new object[]
            {
                StudentClient.CategoryName,
                StaffClient.CategoryName,
                ExternalClient.CategoryName
            });
            cmbCategory.SelectedIndex = 0;

            cmbSearchCategory.Items.Add(AllCategories);
            cmbSearchCategory.Items.AddRange(new object[]
            {
                StudentClient.CategoryName,
                StaffClient.CategoryName,
                ExternalClient.CategoryName
            });
            cmbSearchCategory.SelectedIndex = 0;

            UpdateDiscountPreview();
        }

        /// <summary>Обновляет отображение скидки при смене категории.</summary>
        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateDiscountPreview();
        }

        /// <summary>Показывает величину скидки выбранной категории.</summary>
        private void UpdateDiscountPreview()
        {
            txtDiscount.Text = FormatDiscount(GetCategoryDiscount(cmbCategory.SelectedItem as string));
        }

        /// <summary>Возвращает скидку указанной категории (доля от 0 до 1).</summary>
        private static decimal GetCategoryDiscount(string category)
        {
            if (category == StudentClient.CategoryName)
            {
                return StudentClient.DiscountValue;
            }
            if (category == StaffClient.CategoryName)
            {
                return StaffClient.DiscountValue;
            }
            return ExternalClient.DiscountValue;
        }

        /// <summary>
        /// Фабричный метод: создает объект клиента нужного класса по названию категории.
        /// </summary>
        private static Client CreateClient(string fullName, string category)
        {
            if (category == StudentClient.CategoryName)
            {
                return new StudentClient(fullName);
            }
            if (category == StaffClient.CategoryName)
            {
                return new StaffClient(fullName);
            }
            return new ExternalClient(fullName);
        }

        // ==================== Добавление, изменение, удаление ====================

        /// <summary>Добавляет нового клиента в справочник.</summary>
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                Client newClient = CreateClient(txtName.Text, cmbCategory.SelectedItem.ToString());
                DataManager.Data.Clients.Add(newClient);
                DataManager.Save();

                RefreshGrid();
                ClearInput();
                SetStatus("Клиент добавлен: " + newClient.FullName);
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

        /// <summary>Обновляет данные выбранного клиента.</summary>
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            Client selected = GetSelectedClient();
            if (selected == null)
            {
                ShowWarning("Следует выбрать клиента в таблице.");
                return;
            }

            try
            {
                Client updatedClient = CreateClient(txtName.Text, cmbCategory.SelectedItem.ToString());
                int index = DataManager.Data.Clients.IndexOf(selected);

                if (index >= 0)
                {
                    DataManager.Data.Clients[index] = updatedClient;
                    DataManager.Save();

                    RefreshGrid();
                    ClearInput();
                    SetStatus("Данные клиента обновлены: " + updatedClient.FullName);
                }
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

        /// <summary>Удаляет выбранного клиента из справочника (с подтверждением).</summary>
        private void btnDelete_Click(object sender, EventArgs e)
        {
            Client selected = GetSelectedClient();
            if (selected == null)
            {
                ShowWarning("Следует выбрать клиента в таблице.");
                return;
            }

            if (!Confirm("Вы действительно хотите удалить клиента «" + selected.FullName + "» из справочника?"))
            {
                return;
            }

            try
            {
                DataManager.Data.Clients.Remove(selected);
                DataManager.Save();

                RefreshGrid();
                ClearInput();
                SetStatus("Клиент удален: " + selected.FullName);
            }
            catch (PoolDataException ex)
            {
                ShowError(ex.Message);
            }
        }

        /// <summary>Возвращает клиента, выбранного в таблице, либо null.</summary>
        private Client GetSelectedClient()
        {
            int index = dgvClients.CurrentRow != null ? dgvClients.CurrentRow.Index : -1;

            if (index < 0 || index >= _visibleClients.Count)
            {
                return null;
            }

            return _visibleClients[index];
        }

        /// <summary>Переносит данные выбранной строки в поля ввода.</summary>
        private void dgvClients_SelectionChanged(object sender, EventArgs e)
        {
            Client selected = GetSelectedClient();
            if (selected == null)
            {
                return;
            }

            txtName.Text = selected.FullName;
            cmbCategory.SelectedItem = selected.Category;
        }

        /// <summary>Очищает поля ввода клиента.</summary>
        private void ClearInput()
        {
            txtName.Clear();
            cmbCategory.SelectedIndex = 0;
            txtName.Focus();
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
        /// Перечитывает данные из памяти: повторяет текущие условия поиска
        /// и обновляет таблицу. Вызывается кнопкой «Обновить» и автоматически
        /// при активации окна.
        /// </summary>
        private void ReloadData()
        {
            decimal minDiscountPercent = 0m;

            if (!string.IsNullOrWhiteSpace(txtSearchDiscount.Text))
            {
                // при обновлении некорректное значение ошибкой не считается:
                // фильтр по скидке просто не применяется
                TryParsePercent(txtSearchDiscount.Text, out minDiscountPercent);
            }

            string category = cmbSearchCategory.SelectedIndex <= 0
                ? null
                : cmbSearchCategory.SelectedItem.ToString();

            _visibleClients = DataQuery.SearchClients(
                DataManager.Data.Clients,
                txtSearchName.Text,
                category,
                minDiscountPercent / 100m);

            RefreshGrid();
        }

        // ==================== Поиск и сортировка ====================

        /// <summary>Выполняет поиск клиентов по трем параметрам.</summary>
        private void btnSearch_Click(object sender, EventArgs e)
        {
            decimal minDiscountPercent = 0m;

            if (!string.IsNullOrWhiteSpace(txtSearchDiscount.Text)
                && !TryParsePercent(txtSearchDiscount.Text, out minDiscountPercent))
            {
                ShowWarning("Следует ввести корректное значение скидки (0–100).");
                return;
            }

            string category = cmbSearchCategory.SelectedIndex <= 0
                ? null
                : cmbSearchCategory.SelectedItem.ToString();

            _visibleClients = DataQuery.SearchClients(
                DataManager.Data.Clients,
                txtSearchName.Text,
                category,
                minDiscountPercent / 100m);

            RefreshGrid();
            SetStatus("Результат поиска: " + _visibleClients.Count + " зап.");
        }

        /// <summary>Сбрасывает условия поиска и показывает весь справочник.</summary>
        private void btnReset_Click(object sender, EventArgs e)
        {
            txtSearchName.Clear();
            txtSearchDiscount.Clear();
            cmbSearchCategory.SelectedIndex = 0;

            _visibleClients = new List<Client>(DataManager.Data.Clients);
            RefreshGrid();
            SetStatus("Поиск сброшен, отображается весь справочник.");
        }

        /// <summary>Сортирует клиентов по ФИО.</summary>
        private void btnSortName_Click(object sender, EventArgs e)
        {
            _visibleClients = DataQuery.SortClientsByName(_visibleClients);
            RefreshGrid();
            SetStatus("Отсортировано по ФИО (по возрастанию).");
        }

        /// <summary>Сортирует клиентов по убыванию скидки.</summary>
        private void btnSortDiscount_Click(object sender, EventArgs e)
        {
            _visibleClients = DataQuery.SortClientsByDiscount(_visibleClients);
            RefreshGrid();
            SetStatus("Отсортировано по скидке (по убыванию).");
        }

        // ==================== Отображение таблицы ====================

        /// <summary>Обновляет таблицу клиентов и счетчики записей.</summary>
        private void RefreshGrid()
        {
            var view = new List<object>();

            foreach (Client client in _visibleClients)
            {
                view.Add(new
                {
                    FullName = client.FullName,
                    Category = client.Category,
                    DiscountText = FormatDiscount(client.GetDiscount())
                });
            }

            dgvClients.DataSource = null;
            dgvClients.DataSource = view;

            lblCount.Text = "Всего клиентов: " + DataManager.Data.Clients.Count +
                            " | Отображено: " + _visibleClients.Count;
        }

        // ==================== Вспомогательные методы ====================

        private static string FormatDiscount(decimal share)
        {
            return (share * 100m).ToString("0") + " %";
        }

        private static bool TryParsePercent(string text, out decimal percent)
        {
            return decimal.TryParse(text, out percent) && percent >= 0m && percent <= 100m;
        }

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

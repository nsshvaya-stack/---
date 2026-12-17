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
    /// Модуль «Услуги»: ведение справочника услуг бассейна —
    /// просмотр, добавление, редактирование, удаление, поиск и сортировка.
    /// </summary>
    public partial class ServicesForm : Form
    {
        private const string AllTypes = "Все типы";

        // Отображаемый список (результат поиска или сортировки)
        private List<Service> _visibleServices = new List<Service>();

        /// <summary>
        /// Конструктор окна «Услуги».
        /// </summary>
        public ServicesForm()
        {
            InitializeComponent();
            FillServiceTypes();
            _visibleServices = new List<Service>(DataManager.Data.Services);
            RefreshGrid();
            this.Activated += ModuleForm_Activated;
        }

        // ==================== Справочники и отображение ====================

        /// <summary>Заполняет списки типов услуг.</summary>
        private void FillServiceTypes()
        {
            cmbType.Items.AddRange(new object[] { "Посещение", "Абонемент", "Услуга", "Прокат" });
            cmbType.SelectedIndex = 0;

            cmbSearchType.Items.Add(AllTypes);
            cmbSearchType.Items.AddRange(new object[] { "Посещение", "Абонемент", "Услуга", "Прокат" });
            cmbSearchType.SelectedIndex = 0;
        }

        // ==================== Добавление, изменение, удаление ====================

        /// <summary>Добавляет новую услугу в справочник.</summary>
        private void btnAdd_Click(object sender, EventArgs e)
        {
            decimal price;
            if (!TryParsePrice(txtPrice.Text, out price))
            {
                ShowWarning("Следует ввести название услуги и корректную цену (неотрицательное число).");
                return;
            }

            try
            {
                Service newService = new Service(txtName.Text, cmbType.SelectedItem.ToString(), price);
                DataManager.Data.Services.Add(newService);
                DataManager.Save();

                RefreshGrid();
                ClearInput();
                SetStatus("Услуга добавлена: " + newService.Name);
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

        /// <summary>Обновляет данные выбранной услуги.</summary>
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            Service selected = GetSelectedService();
            if (selected == null)
            {
                ShowWarning("Следует выбрать услугу в таблице.");
                return;
            }

            decimal price;
            if (!TryParsePrice(txtPrice.Text, out price))
            {
                ShowWarning("Следует ввести корректную цену (неотрицательное число).");
                return;
            }

            try
            {
                Service updatedService = new Service(txtName.Text, cmbType.SelectedItem.ToString(), price);
                int index = DataManager.Data.Services.IndexOf(selected);

                if (index >= 0)
                {
                    DataManager.Data.Services[index] = updatedService;
                    DataManager.Save();

                    RefreshGrid();
                    ClearInput();
                    SetStatus("Данные услуги обновлены: " + updatedService.Name);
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

        /// <summary>Удаляет выбранную услугу из справочника (с подтверждением).</summary>
        private void btnDelete_Click(object sender, EventArgs e)
        {
            Service selected = GetSelectedService();
            if (selected == null)
            {
                ShowWarning("Следует выбрать услугу в таблице.");
                return;
            }

            if (!Confirm("Вы действительно хотите удалить услугу «" + selected.Name + "» из справочника?"))
            {
                return;
            }

            try
            {
                DataManager.Data.Services.Remove(selected);
                DataManager.Save();

                RefreshGrid();
                ClearInput();
                SetStatus("Услуга удалена: " + selected.Name);
            }
            catch (PoolDataException ex)
            {
                ShowError(ex.Message);
            }
        }

        /// <summary>Возвращает услугу, выбранную в таблице, либо null.</summary>
        private Service GetSelectedService()
        {
            int index = dgvServices.CurrentRow != null ? dgvServices.CurrentRow.Index : -1;

            if (index < 0 || index >= _visibleServices.Count)
            {
                return null;
            }

            return _visibleServices[index];
        }

        /// <summary>Переносит данные выбранной строки в поля ввода.</summary>
        private void dgvServices_SelectionChanged(object sender, EventArgs e)
        {
            Service selected = GetSelectedService();
            if (selected == null)
            {
                return;
            }

            txtName.Text = selected.Name;
            cmbType.SelectedItem = selected.ServiceType;
            txtPrice.Text = selected.BasePrice.ToString("0.00");
        }

        /// <summary>Очищает поля ввода услуги.</summary>
        private void ClearInput()
        {
            txtName.Clear();
            txtPrice.Clear();
            cmbType.SelectedIndex = 0;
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
            decimal? priceFrom = null;
            decimal? priceTo = null;
            decimal value;

            if (!string.IsNullOrWhiteSpace(txtPriceFrom.Text)
                && TryParsePrice(txtPriceFrom.Text, out value))
            {
                priceFrom = value;
            }

            if (!string.IsNullOrWhiteSpace(txtPriceTo.Text)
                && TryParsePrice(txtPriceTo.Text, out value))
            {
                priceTo = value;
            }

            string serviceType = cmbSearchType.SelectedIndex <= 0
                ? null
                : cmbSearchType.SelectedItem.ToString();

            _visibleServices = DataQuery.SearchServices(
                DataManager.Data.Services,
                txtSearchName.Text,
                serviceType,
                priceFrom,
                priceTo);

            RefreshGrid();
        }

        // ==================== Поиск и сортировка ====================

        /// <summary>Выполняет поиск услуг по названию, типу и диапазону цен.</summary>
        private void btnSearch_Click(object sender, EventArgs e)
        {
            decimal? priceFrom = null;
            decimal? priceTo = null;

            if (!string.IsNullOrWhiteSpace(txtPriceFrom.Text))
            {
                decimal value;
                if (!TryParsePrice(txtPriceFrom.Text, out value))
                {
                    ShowWarning("Следует ввести корректную минимальную цену.");
                    return;
                }
                priceFrom = value;
            }

            if (!string.IsNullOrWhiteSpace(txtPriceTo.Text))
            {
                decimal value;
                if (!TryParsePrice(txtPriceTo.Text, out value))
                {
                    ShowWarning("Следует ввести корректную максимальную цену.");
                    return;
                }
                priceTo = value;
            }

            string serviceType = cmbSearchType.SelectedIndex <= 0
                ? null
                : cmbSearchType.SelectedItem.ToString();

            _visibleServices = DataQuery.SearchServices(
                DataManager.Data.Services,
                txtSearchName.Text,
                serviceType,
                priceFrom,
                priceTo);

            RefreshGrid();
            SetStatus("Результат поиска: " + _visibleServices.Count + " зап.");
        }

        /// <summary>Сбрасывает условия поиска и показывает весь справочник.</summary>
        private void btnReset_Click(object sender, EventArgs e)
        {
            txtSearchName.Clear();
            txtPriceFrom.Clear();
            txtPriceTo.Clear();
            cmbSearchType.SelectedIndex = 0;

            _visibleServices = new List<Service>(DataManager.Data.Services);
            RefreshGrid();
            SetStatus("Поиск сброшен, отображается весь справочник.");
        }

        /// <summary>Сортирует услуги по названию.</summary>
        private void btnSortName_Click(object sender, EventArgs e)
        {
            _visibleServices = DataQuery.SortServicesByName(_visibleServices);
            RefreshGrid();
            SetStatus("Отсортировано по названию (по возрастанию).");
        }

        /// <summary>Сортирует услуги по цене.</summary>
        private void btnSortPrice_Click(object sender, EventArgs e)
        {
            _visibleServices = DataQuery.SortServicesByPrice(_visibleServices);
            RefreshGrid();
            SetStatus("Отсортировано по цене (по возрастанию).");
        }

        // ==================== Отображение таблицы ====================

        /// <summary>Обновляет таблицу услуг и счетчик записей.</summary>
        private void RefreshGrid()
        {
            var view = new List<object>();

            foreach (Service service in _visibleServices)
            {
                view.Add(new
                {
                    Name = service.Name,
                    ServiceType = service.ServiceType,
                    PriceText = service.BasePrice.ToString("0.00")
                });
            }

            dgvServices.DataSource = null;
            dgvServices.DataSource = view;

            lblCount.Text = "Всего услуг: " + DataManager.Data.Services.Count +
                            " | Отображено: " + _visibleServices.Count;
        }

        // ==================== Вспомогательные методы ====================

        private static bool TryParsePrice(string text, out decimal price)
        {
            return decimal.TryParse(text, out price) && price >= 0m;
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

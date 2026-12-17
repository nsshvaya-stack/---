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
    /// Модуль «Расходы»: учет затрат бассейна — просмотр, добавление,
    /// редактирование, удаление, поиск и сортировка расходов.
    /// Модуль доступен только администратору.
    /// </summary>
    public partial class ExpensesForm : Form
    {
        // Отображаемый список (результат поиска или сортировки)
        private List<Expense> _visibleExpenses = new List<Expense>();

        /// <summary>
        /// Конструктор окна «Расходы».
        /// </summary>
        public ExpensesForm()
        {
            InitializeComponent();
            _visibleExpenses = DataQuery.SortExpensesByDate(DataManager.Data.Expenses);
            RefreshGrid();
            this.Activated += ModuleForm_Activated;
        }

        // ==================== Добавление, изменение, удаление ====================

        /// <summary>Добавляет новый расход.</summary>
        private void btnAdd_Click(object sender, EventArgs e)
        {
            decimal amount;
            if (!TryParseAmount(txtAmount.Text, out amount))
            {
                ShowWarning("Следует ввести корректное назначение и сумму (положительное число).");
                return;
            }

            try
            {
                Expense newExpense = new Expense(txtPurpose.Text, amount, DateTime.Today);
                DataManager.Data.Expenses.Add(newExpense);
                DataManager.Save();

                RefreshGrid();
                ClearInput();
                SetStatus("Расход добавлен: " + newExpense.Purpose + " на сумму " + newExpense.Amount.ToString("0.00") + " руб.");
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

        /// <summary>Обновляет данные выбранного расхода.</summary>
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            Expense selected = GetSelectedExpense();
            if (selected == null)
            {
                ShowWarning("Следует выбрать расход в таблице.");
                return;
            }

            decimal amount;
            if (!TryParseAmount(txtAmount.Text, out amount))
            {
                ShowWarning("Следует ввести корректную сумму (положительное число).");
                return;
            }

            try
            {
                string purpose = txtPurpose.Text.Trim();
                selected.Purpose = purpose;
                selected.Amount = amount;
                DataManager.Save();

                RefreshGrid();
                ClearInput();
                SetStatus("Данные расхода обновлены: " + selected.Purpose);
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

        /// <summary>Удаляет выбранный расход (с подтверждением).</summary>
        private void btnDelete_Click(object sender, EventArgs e)
        {
            Expense selected = GetSelectedExpense();
            if (selected == null)
            {
                ShowWarning("Следует выбрать расход в таблице.");
                return;
            }

            if (!Confirm("Вы действительно хотите удалить расход «" + selected.Purpose + "»?"))
            {
                return;
            }

            try
            {
                DataManager.Data.Expenses.Remove(selected);
                DataManager.Save();

                RefreshGrid();
                ClearInput();
                SetStatus("Расход удален: " + selected.Purpose);
            }
            catch (PoolDataException ex)
            {
                ShowError(ex.Message);
            }
        }

        /// <summary>Возвращает расход, выбранный в таблице, либо null.</summary>
        private Expense GetSelectedExpense()
        {
            int index = dgvExpenses.CurrentRow != null ? dgvExpenses.CurrentRow.Index : -1;

            if (index < 0 || index >= _visibleExpenses.Count)
            {
                return null;
            }

            return _visibleExpenses[index];
        }

        /// <summary>Переносит данные выбранной строки в поля ввода.</summary>
        private void dgvExpenses_SelectionChanged(object sender, EventArgs e)
        {
            Expense selected = GetSelectedExpense();
            if (selected == null)
            {
                return;
            }

            txtPurpose.Text = selected.Purpose;
            txtAmount.Text = selected.Amount.ToString("0.00");
        }

        /// <summary>Очищает поля ввода расхода.</summary>
        private void ClearInput()
        {
            txtPurpose.Clear();
            txtAmount.Clear();
            txtPurpose.Focus();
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
            decimal? amountFrom = null;
            decimal? amountTo = null;
            decimal value;

            if (!string.IsNullOrWhiteSpace(txtAmountFrom.Text)
                && TryParseAmount(txtAmountFrom.Text, out value))
            {
                amountFrom = value;
            }

            if (!string.IsNullOrWhiteSpace(txtAmountTo.Text)
                && TryParseAmount(txtAmountTo.Text, out value))
            {
                amountTo = value;
            }

            DateTime? dateFrom = chkUsePeriod.Checked ? dtpDateFrom.Value.Date : (DateTime?)null;
            DateTime? dateTo = chkUsePeriod.Checked ? dtpDateTo.Value.Date : (DateTime?)null;

            _visibleExpenses = DataQuery.SearchExpenses(
                DataManager.Data.Expenses,
                txtSearchPurpose.Text,
                amountFrom,
                amountTo,
                dateFrom,
                dateTo);

            RefreshGrid();
        }

        // ==================== Поиск и сортировка ====================

        /// <summary>Выполняет поиск расходов по назначению, сумме и периоду.</summary>
        private void btnSearch_Click(object sender, EventArgs e)
        {
            decimal? amountFrom = null;
            decimal? amountTo = null;

            if (!string.IsNullOrWhiteSpace(txtAmountFrom.Text))
            {
                decimal value;
                if (!TryParseAmount(txtAmountFrom.Text, out value))
                {
                    ShowWarning("Следует ввести корректную минимальную сумму.");
                    return;
                }
                amountFrom = value;
            }

            if (!string.IsNullOrWhiteSpace(txtAmountTo.Text))
            {
                decimal value;
                if (!TryParseAmount(txtAmountTo.Text, out value))
                {
                    ShowWarning("Следует ввести корректную максимальную сумму.");
                    return;
                }
                amountTo = value;
            }

            DateTime? dateFrom = chkUsePeriod.Checked ? dtpDateFrom.Value.Date : (DateTime?)null;
            DateTime? dateTo = chkUsePeriod.Checked ? dtpDateTo.Value.Date : (DateTime?)null;

            _visibleExpenses = DataQuery.SearchExpenses(
                DataManager.Data.Expenses,
                txtSearchPurpose.Text,
                amountFrom,
                amountTo,
                dateFrom,
                dateTo);

            RefreshGrid();
            SetStatus("Результат поиска: " + _visibleExpenses.Count + " зап.");
        }

        /// <summary>Сбрасывает условия поиска и показывает весь список.</summary>
        private void btnReset_Click(object sender, EventArgs e)
        {
            txtSearchPurpose.Clear();
            txtAmountFrom.Clear();
            txtAmountTo.Clear();
            chkUsePeriod.Checked = false;

            _visibleExpenses = DataQuery.SortExpensesByDate(DataManager.Data.Expenses);
            RefreshGrid();
            SetStatus("Поиск сброшен, отображается весь список расходов.");
        }

        /// <summary>Сортирует расходы по дате.</summary>
        private void btnSortDate_Click(object sender, EventArgs e)
        {
            _visibleExpenses = DataQuery.SortExpensesByDate(_visibleExpenses);
            RefreshGrid();
            SetStatus("Отсортировано по дате (сначала новые).");
        }

        /// <summary>Сортирует расходы по сумме.</summary>
        private void btnSortAmount_Click(object sender, EventArgs e)
        {
            _visibleExpenses = DataQuery.SortExpensesByAmount(_visibleExpenses);
            RefreshGrid();
            SetStatus("Отсортировано по сумме (по убыванию).");
        }

        // ==================== Отображение таблицы ====================

        /// <summary>Обновляет таблицу расходов и счетчик записей.</summary>
        private void RefreshGrid()
        {
            var view = new List<object>();

            foreach (Expense expense in _visibleExpenses)
            {
                view.Add(new
                {
                    DateText = expense.Date.ToString("dd.MM.yyyy"),
                    Purpose = expense.Purpose,
                    AmountText = expense.Amount.ToString("0.00")
                });
            }

            dgvExpenses.DataSource = null;
            dgvExpenses.DataSource = view;

            lblCount.Text = "Всего расходов: " + DataManager.Data.Expenses.Count +
                            " | Отображено: " + _visibleExpenses.Count;
        }

        // ==================== Вспомогательные методы ====================

        private static bool TryParseAmount(string text, out decimal amount)
        {
            return decimal.TryParse(text, out amount) && amount > 0m;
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

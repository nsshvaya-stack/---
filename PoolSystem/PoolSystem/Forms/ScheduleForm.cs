using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using PoolSystem.Data;
using PoolSystem.Exceptions;
using PoolSystem.Models;

namespace PoolSystem.Forms
{
    /// <summary>
    /// Модуль «Расписание секций»: ведение групп школы плавания (добавление,
    /// изменение, удаление), запись клиентов в группы с контролем лимита мест,
    /// отмена записей, поиск по тренеру, дню недели и цене, сортировка
    /// по расписанию, цене и заполненности.
    /// </summary>
    public partial class ScheduleForm : Form
    {
        // Названия дней недели (порядок индексов совпадает с массивом дней)
        private static readonly string[] DayNames =
        {
            "понедельник", "вторник", "среда", "четверг",
            "пятница", "суббота", "воскресенье"
        };

        private static readonly DayOfWeek[] Days =
        {
            DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday,
            DayOfWeek.Friday, DayOfWeek.Saturday, DayOfWeek.Sunday
        };

        // Отображаемые списки (результат поиска или сортировки)
        private List<TrainingSession> _visibleSessions = new List<TrainingSession>();
        private List<Enrollment> _visibleEnrollments = new List<Enrollment>();

        /// <summary>
        /// Конструктор окна «Расписание секций».
        /// </summary>
        public ScheduleForm()
        {
            InitializeComponent();
            FillDayCombos();
            FillClients();
            _visibleSessions = ScheduleStore.SortBySchedule(ScheduleStore.Sessions);
            RefreshSessions();
            this.Activated += ModuleForm_Activated;
        }

        // ==================== Справочники и отображение ====================

        /// <summary>Заполняет списки дней недели в блоке секции и поиска.</summary>
        private void FillDayCombos()
        {
            cmbDay.Items.AddRange(DayNames);
            cmbDay.SelectedIndex = 0;

            cmbSearchDay.Items.Add("все дни");
            cmbSearchDay.Items.AddRange(DayNames);
            cmbSearchDay.SelectedIndex = 0;
        }

        /// <summary>Заполняет список клиентов для записи в секции.</summary>
        private void FillClients()
        {
            cmbClientEnroll.DisplayMember = "FullName";
            cmbClientEnroll.Items.Clear();
            foreach (Client client in DataManager.Data.Clients)
            {
                cmbClientEnroll.Items.Add(client);
            }
            if (cmbClientEnroll.Items.Count > 0)
            {
                cmbClientEnroll.SelectedIndex = 0;
            }
        }

        /// <summary>Обновляет таблицу секций, счетчик и список записей.</summary>
        private void RefreshSessions()
        {
            var view = new List<object>();

            foreach (TrainingSession session in _visibleSessions)
            {
                view.Add(new
                {
                    Name = session.Name,
                    Coach = session.Coach,
                    ScheduleText = session.ScheduleText,
                    DurationText = session.DurationMinutes.ToString(),
                    SeatsText = session.SeatsText,
                    PriceText = session.Price.ToString("0.00")
                });
            }

            dgvSessions.DataSource = null;
            dgvSessions.DataSource = view;

            lblCount.Text = "Всего секций: " + ScheduleStore.Sessions.Count +
                            " | Отображено: " + _visibleSessions.Count +
                            " | Записей клиентов: " + ScheduleStore.Enrollments.Count;

            RefreshEnrollments();
        }

        /// <summary>Обновляет список записанных клиентов выбранной секции.</summary>
        private void RefreshEnrollments()
        {
            TrainingSession session = GetSelectedSession();

            _visibleEnrollments = session == null
                ? new List<Enrollment>()
                : ScheduleStore.GetEnrollmentsForSession(session.Id);

            var view = new List<object>();
            foreach (Enrollment enrollment in _visibleEnrollments)
            {
                view.Add(new
                {
                    ClientFullName = enrollment.ClientFullName,
                    EnrolledAtText = enrollment.EnrolledAt.ToString("dd.MM.yyyy HH:mm")
                });
            }

            dgvEnrollments.DataSource = null;
            dgvEnrollments.DataSource = view;
        }

        /// <summary>Возвращает секцию, выбранную в таблице (или null).</summary>
        private TrainingSession GetSelectedSession()
        {
            int index = dgvSessions.CurrentRow != null ? dgvSessions.CurrentRow.Index : -1;

            if (index < 0 || index >= _visibleSessions.Count)
            {
                return null;
            }

            return _visibleSessions[index];
        }

        /// <summary>Возвращает запись, выбранную в таблице записей (или null).</summary>
        private Enrollment GetSelectedEnrollment()
        {
            int index = dgvEnrollments.CurrentRow != null ? dgvEnrollments.CurrentRow.Index : -1;

            if (index < 0 || index >= _visibleEnrollments.Count)
            {
                return null;
            }

            return _visibleEnrollments[index];
        }

        /// <summary>Подсвечивает полностью заполненные группы в таблице.</summary>
        private void dgvSessions_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _visibleSessions.Count)
            {
                return;
            }

            if (dgvSessions.Columns[e.ColumnIndex].DataPropertyName != "SeatsText")
            {
                return;
            }

            Color seatsColor = _visibleSessions[e.RowIndex].IsFull
                ? Color.FromArgb(178, 34, 34)
                : Color.FromArgb(0, 110, 60);
            e.CellStyle.ForeColor = seatsColor;
            e.CellStyle.SelectionForeColor = seatsColor;
        }

        /// <summary>Обновляет список записей при выборе секции.</summary>
        private void dgvSessions_SelectionChanged(object sender, EventArgs e)
        {
            RefreshEnrollments();
        }

        /// <summary>Возвращает день недели по индексу списка.</summary>
        private static DayOfWeek GetDayByIndex(int index)
        {
            return Days[index];
        }

        // ==================== Добавление, изменение, удаление секций ====================

        /// <summary>Добавляет новую секцию в расписание.</summary>
        private void btnAddSession_Click(object sender, EventArgs e)
        {
            try
            {
                TrainingSession session = ScheduleStore.AddSession(
                    txtName.Text, txtCoach.Text,
                    GetDayByIndex(cmbDay.SelectedIndex),
                    dtpTime.Value.TimeOfDay,
                    (int)nudDuration.Value, (int)nudCapacity.Value, nudPrice.Value);

                AuditLogger.Log("Добавлена секция", session.Name + " (" + session.Coach + ")");

                _visibleSessions = ScheduleStore.SortBySchedule(ScheduleStore.Sessions);
                RefreshSessions();
                SetStatus("Секция добавлена: " + session.Name);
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

        /// <summary>Сохраняет изменения выбранной секции.</summary>
        private void btnSaveSession_Click(object sender, EventArgs e)
        {
            TrainingSession session = GetSelectedSession();
            if (session == null)
            {
                ShowWarning("Следует выбрать секцию в таблице.");
                return;
            }

            try
            {
                ScheduleStore.UpdateSession(
                    session.Id, txtName.Text, txtCoach.Text,
                    GetDayByIndex(cmbDay.SelectedIndex),
                    dtpTime.Value.TimeOfDay,
                    (int)nudDuration.Value, (int)nudCapacity.Value, nudPrice.Value);

                AuditLogger.Log("Изменена секция", session.Name);

                RefreshSessions();
                SetStatus("Изменения сохранены: " + session.Name);
            }
            catch (InvalidOperationException ex)
            {
                ShowWarning(ex.Message);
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

        /// <summary>Удаляет выбранную секцию вместе со всеми записями.</summary>
        private void btnDeleteSession_Click(object sender, EventArgs e)
        {
            TrainingSession session = GetSelectedSession();
            if (session == null)
            {
                ShowWarning("Следует выбрать секцию в таблице.");
                return;
            }

            if (!Confirm("Удалить секцию «" + session.Name + "» вместе со всеми записями (" +
                         session.Occupied + " кл.)? Действие необратимо."))
            {
                return;
            }

            try
            {
                ScheduleStore.RemoveSession(session.Id);

                AuditLogger.Log("Удалена секция", session.Name);

                _visibleSessions = ScheduleStore.SortBySchedule(ScheduleStore.Sessions);
                RefreshSessions();
                SetStatus("Секция удалена: " + session.Name);
            }
            catch (PoolDataException ex)
            {
                ShowError(ex.Message);
            }
        }

        // ==================== Запись и отмена записей ====================

        /// <summary>Записывает выбранного клиента в выбранную секцию.</summary>
        private void btnEnroll_Click(object sender, EventArgs e)
        {
            TrainingSession session = GetSelectedSession();
            if (session == null)
            {
                ShowWarning("Следует выбрать секцию в таблице.");
                return;
            }

            Client client = cmbClientEnroll.SelectedItem as Client;
            if (client == null)
            {
                ShowWarning("Следует выбрать клиента.");
                return;
            }

            try
            {
                ScheduleStore.Enroll(session.Id, client.FullName);

                AuditLogger.Log("Запись клиента в секцию",
                    client.FullName + " — " + session.Name);

                RefreshSessions();
                SetStatus("Клиент записан: " + client.FullName + " → «" + session.Name + "»");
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

        /// <summary>Отменяет выбранную запись клиента в секцию.</summary>
        private void btnCancelEnroll_Click(object sender, EventArgs e)
        {
            Enrollment enrollment = GetSelectedEnrollment();
            if (enrollment == null)
            {
                ShowWarning("Следует выбрать запись в списке записанных клиентов.");
                return;
            }

            if (!Confirm("Отменить запись клиента «" + enrollment.ClientFullName + "»?"))
            {
                return;
            }

            try
            {
                ScheduleStore.CancelEnrollment(enrollment.Id);

                AuditLogger.Log("Отменена запись в секцию", enrollment.ClientFullName);

                RefreshSessions();
                SetStatus("Запись отменена: " + enrollment.ClientFullName);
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
        /// Перечитывает данные из памяти: обновляет список клиентов для записи,
        /// повторяет текущий поиск и обновляет таблицы секций и записей.
        /// Вызывается кнопкой «Обновить» и автоматически при активации окна.
        /// </summary>
        private void ReloadData()
        {
            string clientName = cmbClientEnroll.Text;

            FillClients();

            // восстанавливаем выбор пользователя, если элемент еще существует
            foreach (object item in cmbClientEnroll.Items)
            {
                Client client = item as Client;
                if (client != null && client.FullName == clientName)
                {
                    cmbClientEnroll.SelectedItem = item;
                    break;
                }
            }

            DayOfWeek? day = cmbSearchDay.SelectedIndex <= 0
                ? (DayOfWeek?)null
                : GetDayByIndex(cmbSearchDay.SelectedIndex - 1);

            decimal? priceFrom = chkUsePrice.Checked ? (decimal?)nudPriceFrom.Value : null;
            decimal? priceTo = chkUsePrice.Checked && nudPriceTo.Value > 0m
                ? (decimal?)nudPriceTo.Value
                : null;

            _visibleSessions = ScheduleStore.Search(
                ScheduleStore.Sessions, txtSearchCoach.Text, day, priceFrom, priceTo);

            RefreshSessions();
        }

        // ==================== Поиск и сортировка ====================

        /// <summary>Выполняет поиск секций по тренеру, дню недели и цене.</summary>
        private void btnSearch_Click(object sender, EventArgs e)
        {
            DayOfWeek? day = cmbSearchDay.SelectedIndex <= 0
                ? (DayOfWeek?)null
                : GetDayByIndex(cmbSearchDay.SelectedIndex - 1);

            decimal? priceFrom = chkUsePrice.Checked ? (decimal?)nudPriceFrom.Value : null;
            decimal? priceTo = chkUsePrice.Checked && nudPriceTo.Value > 0m
                ? (decimal?)nudPriceTo.Value
                : null;

            _visibleSessions = ScheduleStore.Search(
                ScheduleStore.Sessions, txtSearchCoach.Text, day, priceFrom, priceTo);

            RefreshSessions();
            SetStatus("Результат поиска: " + _visibleSessions.Count + " зап.");
        }

        /// <summary>Сбрасывает поиск и показывает все секции.</summary>
        private void btnReset_Click(object sender, EventArgs e)
        {
            txtSearchCoach.Clear();
            cmbSearchDay.SelectedIndex = 0;
            chkUsePrice.Checked = false;
            _visibleSessions = ScheduleStore.SortBySchedule(ScheduleStore.Sessions);

            RefreshSessions();
            SetStatus("Поиск сброшен, отображается полное расписание.");
        }

        /// <summary>Сортирует расписание по дням недели и времени.</summary>
        private void btnSortSchedule_Click(object sender, EventArgs e)
        {
            _visibleSessions = ScheduleStore.SortBySchedule(ScheduleStore.Sessions);
            RefreshSessions();
            SetStatus("Отсортировано по расписанию (день, время).");
        }

        /// <summary>Сортирует секции по стоимости.</summary>
        private void btnSortPrice_Click(object sender, EventArgs e)
        {
            _visibleSessions = ScheduleStore.SortByPrice(ScheduleStore.Sessions);
            RefreshSessions();
            SetStatus("Отсортировано по цене (по возрастанию).");
        }

        /// <summary>Сортирует секции по заполненности групп.</summary>
        private void btnSortOccupancy_Click(object sender, EventArgs e)
        {
            _visibleSessions = ScheduleStore.SortByOccupancy(ScheduleStore.Sessions);
            RefreshSessions();
            SetStatus("Отсортировано по заполненности (сначала полные).");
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

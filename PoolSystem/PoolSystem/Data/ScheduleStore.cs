using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using PoolSystem.Exceptions;
using PoolSystem.Models;

namespace PoolSystem.Data
{
    /// <summary>
    /// Класс «Менеджер расписания секций» — хранит список тренировочных секций
    /// и записей клиентов в отдельном файле (schedule_data.json),
    /// не изменяя базовый класс данных AppData. Обеспечивает ведение секций,
    /// запись и отмену записей клиентов с контролем лимита мест,
    /// поиск и сортировку расписания.
    /// </summary>
    public static class ScheduleStore
    {
        /// <summary>Имя файла хранения расписания.</summary>
        public const string FileName = "schedule_data.json";

        private static List<TrainingSession> _sessions = new List<TrainingSession>();
        private static List<Enrollment> _enrollments = new List<Enrollment>();
        private static string _currentPath;

        private static readonly JsonSerializerOptions SerializerOptions = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        /// <summary>Список тренировочных секций в памяти.</summary>
        public static List<TrainingSession> Sessions
        {
            get { return _sessions; }
        }

        /// <summary>Список записей клиентов в секции в памяти.</summary>
        public static List<Enrollment> Enrollments
        {
            get { return _enrollments; }
        }

        /// <summary>Полный путь файла хранения расписания.</summary>
        public static string CurrentPath
        {
            get { return _currentPath; }
        }

        /// <summary>Вспомогательный класс для сериализации двух списков в один файл.</summary>
        private class ScheduleFile
        {
            public List<TrainingSession> Sessions { get; set; }
            public List<Enrollment> Enrollments { get; set; }
        }

        /// <summary>
        /// Инициализация хранилища при старте приложения:
        /// если файл существует — загружается, иначе создается с демонстрационными данными.
        /// </summary>
        public static void Initialize()
        {
            _currentPath = Path.Combine(AppContext.BaseDirectory, FileName);

            if (File.Exists(_currentPath))
            {
                Load(_currentPath);
            }
            else
            {
                CreateDemoData();
                SaveTo(_currentPath);
            }

            AttachEnrollments();
        }

        /// <summary>Загрузка расписания из указанного файла.</summary>
        /// <param name="path">Полный путь файла.</param>
        /// <exception cref="PoolDataException">Файл отсутствует или поврежден.</exception>
        public static void Load(string path)
        {
            try
            {
                if (!File.Exists(path))
                {
                    throw new PoolDataException("Файл расписания не найден: " + path);
                }

                string json = File.ReadAllText(path);
                ScheduleFile loaded = JsonSerializer.Deserialize<ScheduleFile>(json, SerializerOptions);

                _sessions = loaded != null && loaded.Sessions != null
                    ? loaded.Sessions
                    : new List<TrainingSession>();
                _enrollments = loaded != null && loaded.Enrollments != null
                    ? loaded.Enrollments
                    : new List<Enrollment>();
                _currentPath = path;
            }
            catch (JsonException ex)
            {
                throw new PoolDataException("Файл расписания поврежден (нарушена структура JSON).", ex);
            }
            catch (IOException ex)
            {
                throw new PoolDataException("Не удалось прочитать файл расписания.", ex);
            }
        }

        /// <summary>Сохранение расписания в текущий файл.</summary>
        public static void Save()
        {
            if (_currentPath != null)
            {
                SaveTo(_currentPath);
            }
        }

        /// <summary>Сохранение расписания в указанный файл.</summary>
        /// <param name="path">Полный путь файла.</param>
        public static void SaveTo(string path)
        {
            try
            {
                ScheduleFile file = new ScheduleFile
                {
                    Sessions = _sessions,
                    Enrollments = _enrollments
                };
                string json = JsonSerializer.Serialize(file, SerializerOptions);
                File.WriteAllText(path, json);
                _currentPath = path;
            }
            catch (IOException ex)
            {
                throw new PoolDataException("Не удалось сохранить файл расписания.", ex);
            }
        }

        /// <summary>Связывает секции с их записями после загрузки данных.</summary>
        private static void AttachEnrollments()
        {
            foreach (TrainingSession session in _sessions)
            {
                session.Enrollments = _enrollments
                    .Where(e => e.SessionId == session.Id)
                    .ToList();
            }
        }

        /// <summary>
        /// Добавляет новую секцию и сохраняет хранилище.
        /// </summary>
        /// <param name="name">Название секции.</param>
        /// <param name="coach">ФИО тренера.</param>
        /// <param name="dayOfWeek">День недели занятий.</param>
        /// <param name="startTime">Время начала.</param>
        /// <param name="durationMinutes">Продолжительность, минут.</param>
        /// <param name="capacity">Лимит мест.</param>
        /// <param name="price">Стоимость занятий за месяц, руб.</param>
        /// <returns>Созданная секция.</returns>
        public static TrainingSession AddSession(string name, string coach, DayOfWeek dayOfWeek,
                                                 TimeSpan startTime, int durationMinutes,
                                                 int capacity, decimal price)
        {
            TrainingSession session = new TrainingSession(
                GetNextSessionId(), name, coach, dayOfWeek, startTime, durationMinutes, capacity, price);
            _sessions.Add(session);
            Save();
            return session;
        }

        /// <summary>
        /// Изменяет параметры существующей секции и сохраняет хранилище.
        /// </summary>
        /// <param name="id">Номер изменяемой секции.</param>
        /// <param name="name">Новое название секции.</param>
        /// <param name="coach">Новое ФИО тренера.</param>
        /// <param name="dayOfWeek">Новый день недели занятий.</param>
        /// <param name="startTime">Новое время начала.</param>
        /// <param name="durationMinutes">Новая продолжительность, минут.</param>
        /// <param name="capacity">Новый лимит мест (не меньше числа записанных).</param>
        /// <param name="price">Новая стоимость, руб.</param>
        public static void UpdateSession(int id, string name, string coach, DayOfWeek dayOfWeek,
                                         TimeSpan startTime, int durationMinutes,
                                         int capacity, decimal price)
        {
            TrainingSession session = FindSessionById(id);

            if (capacity < session.Occupied)
            {
                throw new InvalidOperationException(
                    "Лимит мест не может быть меньше числа уже записанных клиентов (" +
                    session.Occupied + ").");
            }

            session.Name = name;
            session.Coach = coach;
            session.DayOfWeek = dayOfWeek;
            session.StartTime = startTime;
            session.DurationMinutes = durationMinutes;
            session.Capacity = capacity;
            session.Price = price;
            Save();
        }

        /// <summary>
        /// Удаляет секцию вместе со всеми записями в нее и сохраняет хранилище.
        /// </summary>
        /// <param name="id">Номер удаляемой секции.</param>
        public static void RemoveSession(int id)
        {
            TrainingSession session = FindSessionById(id);
            _sessions.Remove(session);
            _enrollments.RemoveAll(e => e.SessionId == id);
            Save();
        }

        /// <summary>
        /// Записывает клиента в секцию с контролем лимита мест и повторной записи.
        /// </summary>
        /// <param name="sessionId">Номер секции.</param>
        /// <param name="clientFullName">ФИО клиента.</param>
        /// <returns>Созданная запись.</returns>
        /// <exception cref="InvalidOperationException">Мест нет или клиент уже записан.</exception>
        public static Enrollment Enroll(int sessionId, string clientFullName)
        {
            TrainingSession session = FindSessionById(sessionId);

            if (session.IsFull)
            {
                throw new InvalidOperationException(
                    "В группу «" + session.Name + "» записано уже все место (лимит " +
                    session.Capacity + ").");
            }

            bool alreadyEnrolled = _enrollments.Any(e =>
                e.SessionId == sessionId &&
                string.Equals(e.ClientFullName, clientFullName.Trim(), StringComparison.OrdinalIgnoreCase));

            if (alreadyEnrolled)
            {
                throw new InvalidOperationException(
                    "Клиент " + clientFullName + " уже записан в группу «" + session.Name + "».");
            }

            Enrollment enrollment = new Enrollment(GetNextEnrollmentId(), sessionId, clientFullName);
            _enrollments.Add(enrollment);
            session.Enrollments.Add(enrollment);
            Save();
            return enrollment;
        }

        /// <summary>
        /// Отменяет запись клиента в секцию и сохраняет хранилище.
        /// </summary>
        /// <param name="enrollmentId">Номер отменяемой записи.</param>
        public static void CancelEnrollment(int enrollmentId)
        {
            Enrollment enrollment = _enrollments.FirstOrDefault(e => e.Id == enrollmentId);
            if (enrollment == null)
            {
                throw new PoolDataException("Запись №" + enrollmentId + " не найдена.");
            }

            _enrollments.Remove(enrollment);

            TrainingSession session = _sessions.FirstOrDefault(s => s.Id == enrollment.SessionId);
            if (session != null && session.Enrollments != null)
            {
                session.Enrollments.Remove(enrollment);
            }

            Save();
        }

        /// <summary>Возвращает секцию по номеру или бросает исключение.</summary>
        /// <param name="id">Номер секции.</param>
        public static TrainingSession FindSessionById(int id)
        {
            TrainingSession session = _sessions.FirstOrDefault(s => s.Id == id);
            if (session == null)
            {
                throw new PoolDataException("Секция №" + id + " не найдена.");
            }
            return session;
        }

        /// <summary>Возвращает список записей выбранной секции.</summary>
        /// <param name="sessionId">Номер секции.</param>
        public static List<Enrollment> GetEnrollmentsForSession(int sessionId)
        {
            return _enrollments
                .Where(e => e.SessionId == sessionId)
                .OrderBy(e => e.ClientFullName)
                .ToList();
        }

        /// <summary>
        /// Поиск секций: по части ФИО тренера, дню недели и диапазону цен.
        /// </summary>
        /// <param name="sessions">Исходный список секций.</param>
        /// <param name="coachPattern">Часть ФИО тренера (пусто — не учитывается).</param>
        /// <param name="dayOfWeek">День недели или null — все дни.</param>
        /// <param name="priceFrom">Нижняя граница цены или null.</param>
        /// <param name="priceTo">Верхняя граница цены или null.</param>
        public static List<TrainingSession> Search(List<TrainingSession> sessions, string coachPattern,
                                                   DayOfWeek? dayOfWeek, decimal? priceFrom, decimal? priceTo)
        {
            IEnumerable<TrainingSession> query = sessions ?? new List<TrainingSession>();

            if (!string.IsNullOrWhiteSpace(coachPattern))
            {
                string pattern = coachPattern.Trim().ToLowerInvariant();
                query = query.Where(s => s.Coach.ToLowerInvariant().Contains(pattern));
            }

            if (dayOfWeek.HasValue)
            {
                query = query.Where(s => s.DayOfWeek == dayOfWeek.Value);
            }

            if (priceFrom.HasValue)
            {
                query = query.Where(s => s.Price >= priceFrom.Value);
            }

            if (priceTo.HasValue)
            {
                query = query.Where(s => s.Price <= priceTo.Value);
            }

            return query.ToList();
        }

        /// <summary>Сортировка расписания по расписанию (день недели, затем время).</summary>
        public static List<TrainingSession> SortBySchedule(List<TrainingSession> sessions)
        {
            return (sessions ?? new List<TrainingSession>())
                   .OrderBy(s => s.DayOfWeek == DayOfWeek.Sunday ? 7 : (int)s.DayOfWeek)
                   .ThenBy(s => s.StartTime)
                   .ToList();
        }

        /// <summary>Сортировка секций по стоимости (по возрастанию).</summary>
        public static List<TrainingSession> SortByPrice(List<TrainingSession> sessions)
        {
            return (sessions ?? new List<TrainingSession>())
                   .OrderBy(s => s.Price)
                   .ThenBy(s => s.Name)
                   .ToList();
        }

        /// <summary>Сортировка секций по заполненности (сначала самые заполненные).</summary>
        public static List<TrainingSession> SortByOccupancy(List<TrainingSession> sessions)
        {
            return (sessions ?? new List<TrainingSession>())
                   .OrderByDescending(s => (double)s.Occupied / Math.Max(1, s.Capacity))
                   .ThenBy(s => s.Name)
                   .ToList();
        }

        /// <summary>Сбрасывает хранилище к демонстрационному набору данных.</summary>
        public static void ResetToDemo()
        {
            CreateDemoData();
            Save();
            AttachEnrollments();
        }

        /// <summary>Возвращает следующий свободный номер секции.</summary>
        private static int GetNextSessionId()
        {
            return _sessions.Count == 0 ? 1 : _sessions.Max(s => s.Id) + 1;
        }

        /// <summary>Возвращает следующий свободный номер записи.</summary>
        private static int GetNextEnrollmentId()
        {
            return _enrollments.Count == 0 ? 1 : _enrollments.Max(e => e.Id) + 1;
        }

        /// <summary>
        /// Создает демонстрационный набор секций и записей клиентов.
        /// </summary>
        private static void CreateDemoData()
        {
            _sessions = new List<TrainingSession>();
            _enrollments = new List<Enrollment>();

            TrainingSession aquaAerobics = new TrainingSession(
                1, "Аквааэробика", "Николаева Елена Сергеевна", DayOfWeek.Tuesday,
                new TimeSpan(18, 0, 0), 60, 12, 25.00m);
            TrainingSession schoolSwimming = new TrainingSession(
                2, "Школа плавания «Малыш»", "Козловский Дмитрий Андреевич", DayOfWeek.Monday,
                new TimeSpan(16, 30, 0), 45, 8, 30.00m);
            TrainingSession fitnessSwimming = new TrainingSession(
                3, "Плавание для взрослых", "Николаева Елена Сергеевна", DayOfWeek.Wednesday,
                new TimeSpan(19, 30, 0), 90, 10, 28.00m);
            TrainingSession waterPolo = new TrainingSession(
                4, "Водное поло (продвинутые)", "Козловский Дмитрий Андреевич", DayOfWeek.Saturday,
                new TimeSpan(11, 0, 0), 120, 6, 35.00m);

            _sessions.Add(aquaAerobics);
            _sessions.Add(schoolSwimming);
            _sessions.Add(fitnessSwimming);
            _sessions.Add(waterPolo);

            AddDemoEnrollment(1, "Иванов Иван Иванович");
            AddDemoEnrollment(2, "Иванов Иван Иванович");
            AddDemoEnrollment(2, "Петрова Мария Сергеевна");
            AddDemoEnrollment(3, "Сидоров Алексей Павлович");
            AddDemoEnrollment(3, "Козловская Ольга Николаевна");
            AddDemoEnrollment(3, "Петрова Мария Сергеевна");
            AddDemoEnrollment(4, "Сидоров Алексей Павлович");

            AttachEnrollments();
        }

        /// <summary>Добавляет демонстрационную запись в секцию.</summary>
        private static void AddDemoEnrollment(int sessionId, string clientFullName)
        {
            Enrollment enrollment = new Enrollment(GetNextEnrollmentId(), sessionId, clientFullName);
            _enrollments.Add(enrollment);
        }
    }
}

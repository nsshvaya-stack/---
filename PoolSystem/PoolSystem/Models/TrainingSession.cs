using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace PoolSystem.Models
{
    /// <summary>
    /// Класс «Тренировочная секция» — группа занятий школой плавания
    /// (день недели, время начала, тренер, лимит мест, стоимость).
    /// Дополнительный класс проекта: хранилище записей клиентов —
    /// см. Data/ScheduleStore.cs.
    /// </summary>
    public class TrainingSession
    {
        private int _id;
        private string _name;
        private string _coach;
        private DayOfWeek _dayOfWeek;
        private TimeSpan _startTime;
        private int _durationMinutes;
        private int _capacity;
        private decimal _price;

        /// <summary>Порядковый номер секции (присваивается менеджером данных).</summary>
        public int Id
        {
            get { return _id; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Номер секции не может быть отрицательным.", nameof(value));
                }
                _id = value;
            }
        }

        /// <summary>Название секции (группы).</summary>
        public string Name
        {
            get { return _name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Название секции не может быть пустым.", nameof(value));
                }
                _name = value.Trim();
            }
        }

        /// <summary>ФИО тренера.</summary>
        public string Coach
        {
            get { return _coach; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("ФИО тренера не может быть пустым.", nameof(value));
                }
                _coach = value.Trim();
            }
        }

        /// <summary>День недели проведения занятий.</summary>
        public DayOfWeek DayOfWeek
        {
            get { return _dayOfWeek; }
            set { _dayOfWeek = value; }
        }

        /// <summary>Время начала занятий.</summary>
        public TimeSpan StartTime
        {
            get { return _startTime; }
            set
            {
                if (value < TimeSpan.Zero || value >= TimeSpan.FromDays(1))
                {
                    throw new ArgumentException("Время начала должно быть в пределах суток.", nameof(value));
                }
                _startTime = value;
            }
        }

        /// <summary>Продолжительность занятия, минут.</summary>
        public int DurationMinutes
        {
            get { return _durationMinutes; }
            set
            {
                if (value <= 0 || value > 600)
                {
                    throw new ArgumentException("Продолжительность должна быть от 1 до 600 минут.", nameof(value));
                }
                _durationMinutes = value;
            }
        }

        /// <summary>Лимит мест в группе (количество одновременно записанных клиентов).</summary>
        public int Capacity
        {
            get { return _capacity; }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("Лимит мест должен быть положительным числом.", nameof(value));
                }
                _capacity = value;
            }
        }

        /// <summary>Стоимость занятий за месяц, руб.</summary>
        public decimal Price
        {
            get { return _price; }
            set
            {
                if (value < 0m)
                {
                    throw new ArgumentException("Стоимость занятий не может быть отрицательной.", nameof(value));
                }
                _price = value;
            }
        }

        /// <summary>
        /// Записанные клиенты. Список не сериализуется вместе с секцией:
        /// записи хранятся в отдельном списке менеджера данных.
        /// </summary>
        [JsonIgnore]
        public List<Enrollment> Enrollments { get; set; }

        /// <summary>Количество записанных клиентов.</summary>
        public int Occupied
        {
            get { return Enrollments == null ? 0 : Enrollments.Count; }
        }

        /// <summary>Количество свободных мест.</summary>
        public int AvailableSeats
        {
            get { return Math.Max(0, _capacity - Occupied); }
        }

        /// <summary>Группа заполнена полностью.</summary>
        public bool IsFull
        {
            get { return Occupied >= _capacity; }
        }

        /// <summary>Краткое расписание для отображения: «вт 18:00–19:00».</summary>
        public string ScheduleText
        {
            get
            {
                return GetShortDayName(DayOfWeek) + " " +
                       StartTime.ToString(@"hh\:mm") + "–" +
                       StartTime.Add(DurationMinutes > 0 ? TimeSpan.FromMinutes(DurationMinutes) : TimeSpan.Zero)
                              .ToString(@"hh\:mm");
            }
        }

        /// <summary>Текст «занято / всего» для отображения в таблице.</summary>
        public string SeatsText
        {
            get
            {
                return Occupied + " / " + _capacity + (IsFull ? " (мест нет)" : string.Empty);
            }
        }

        /// <summary>
        /// Конструктор тренировочной секции.
        /// </summary>
        /// <param name="id">Порядковый номер секции.</param>
        /// <param name="name">Название секции.</param>
        /// <param name="coach">ФИО тренера.</param>
        /// <param name="dayOfWeek">День недели занятий.</param>
        /// <param name="startTime">Время начала.</param>
        /// <param name="durationMinutes">Продолжительность, минут.</param>
        /// <param name="capacity">Лимит мест.</param>
        /// <param name="price">Стоимость занятий за месяц, руб.</param>
        public TrainingSession(int id, string name, string coach, DayOfWeek dayOfWeek,
                               TimeSpan startTime, int durationMinutes, int capacity, decimal price)
        {
            Id = id;
            Name = name;
            Coach = coach;
            DayOfWeek = dayOfWeek;
            StartTime = startTime;
            DurationMinutes = durationMinutes;
            Capacity = capacity;
            Price = price;
            Enrollments = new List<Enrollment>();
        }

        /// <summary>Пустой конструктор — необходим для сериализации данных.</summary>
        public TrainingSession()
        {
            Enrollments = new List<Enrollment>();
        }

        /// <summary>Возвращает короткое название дня недели («пн», «вт», …).</summary>
        private static string GetShortDayName(DayOfWeek day)
        {
            switch (day)
            {
                case DayOfWeek.Monday: return "пн";
                case DayOfWeek.Tuesday: return "вт";
                case DayOfWeek.Wednesday: return "ср";
                case DayOfWeek.Thursday: return "чт";
                case DayOfWeek.Friday: return "пт";
                case DayOfWeek.Saturday: return "сб";
                default: return "вс";
            }
        }

        /// <summary>
        /// Строковое представление секции для выпадающих списков.
        /// </summary>
        public override string ToString()
        {
            return Name + " — " + GetShortDayName(DayOfWeek) + " " +
                   StartTime.ToString(@"hh\:mm") + " (" + Occupied + "/" + _capacity + ")";
        }
    }
}

using System;

namespace PoolSystem.Models
{
    /// <summary>
    /// Класс «Запись в секцию» — факт записи клиента в тренировочную секцию.
    /// Связывает клиента (по ФИО) с секцией (по номеру) и фиксирует дату записи.
    /// Дополнительный класс проекта: записи хранятся в отдельном файле данных
    /// (см. Data/ScheduleStore.cs).
    /// </summary>
    public class Enrollment
    {
        private int _id;
        private int _sessionId;
        private string _clientFullName;
        private DateTime _enrolledAt;

        /// <summary>Порядковый номер записи (присваивается менеджером данных).</summary>
        public int Id
        {
            get { return _id; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Номер записи не может быть отрицательным.", nameof(value));
                }
                _id = value;
            }
        }

        /// <summary>Номер секции, в которую записан клиент.</summary>
        public int SessionId
        {
            get { return _sessionId; }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("Номер секции должен быть положительным числом.", nameof(value));
                }
                _sessionId = value;
            }
        }

        /// <summary>ФИО записанного клиента.</summary>
        public string ClientFullName
        {
            get { return _clientFullName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("ФИО клиента не может быть пустым.", nameof(value));
                }
                _clientFullName = value.Trim();
            }
        }

        /// <summary>Дата и время записи.</summary>
        public DateTime EnrolledAt
        {
            get { return _enrolledAt; }
            set { _enrolledAt = value; }
        }

        /// <summary>
        /// Конструктор записи клиента в секцию.
        /// </summary>
        /// <param name="id">Порядковый номер записи.</param>
        /// <param name="sessionId">Номер секции.</param>
        /// <param name="clientFullName">ФИО клиента.</param>
        public Enrollment(int id, int sessionId, string clientFullName)
        {
            Id = id;
            SessionId = sessionId;
            ClientFullName = clientFullName;
            _enrolledAt = DateTime.Now;
        }

        /// <summary>Пустой конструктор — необходим для сериализации данных.</summary>
        public Enrollment()
        {
        }

        /// <summary>
        /// Строковое представление записи для отображения в списках.
        /// </summary>
        public override string ToString()
        {
            return ClientFullName + " (записан " + EnrolledAt.ToString("dd.MM.yyyy HH:mm") + ")";
        }
    }
}

using System;

namespace PoolSystem.Models
{
    /// <summary>
    /// Класс «Абонементная карточка» — карточка на посещение бассейна,
    /// приобретаемая клиентом: набор посещений (например, 8) или безлимит
    /// на срок действия. Дополнительный класс проекта: базовые классы
    /// не изменяются, карточка связывается с клиентом по ФИО и хранится
    /// в отдельном файле данных (см. Data/SubscriptionStore.cs).
    /// </summary>
    public class SubscriptionCard
    {
        private int _id;
        private string _clientFullName;
        private string _serviceName;
        private DateTime _purchaseDate;
        private int _visitsTotal;
        private int _visitsUsed;
        private DateTime _validUntil;
        private decimal _cost;

        /// <summary>Порядковый номер карточки (присваивается менеджером данных).</summary>
        public int Id
        {
            get { return _id; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Номер карточки не может быть отрицательным.", nameof(value));
                }
                _id = value;
            }
        }

        /// <summary>ФИО клиента, на которого оформлена карточка.</summary>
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

        /// <summary>Название абонементной услуги.</summary>
        public string ServiceName
        {
            get { return _serviceName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Название услуги не может быть пустым.", nameof(value));
                }
                _serviceName = value.Trim();
            }
        }

        /// <summary>Дата оформления карточки.</summary>
        public DateTime PurchaseDate
        {
            get { return _purchaseDate; }
            set { _purchaseDate = value; }
        }

        /// <summary>Общее количество посещений по карточке (0 — безлимит).</summary>
        public int VisitsTotal
        {
            get { return _visitsTotal; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Количество посещений не может быть отрицательным (0 — безлимит).", nameof(value));
                }
                if (_visitsTotal > 0 && value < _visitsUsed)
                {
                    throw new ArgumentException("Общее количество посещений не может быть меньше уже использованных.", nameof(value));
                }
                _visitsTotal = value;
            }
        }

        /// <summary>Количество использованных посещений.</summary>
        public int VisitsUsed
        {
            get { return _visitsUsed; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Количество использованных посещений не может быть отрицательным.", nameof(value));
                }
                if (_visitsTotal > 0 && value > _visitsTotal)
                {
                    throw new ArgumentException("Использованных посещений не может быть больше общего количества.", nameof(value));
                }
                _visitsUsed = value;
            }
        }

        /// <summary>Дата окончания действия карточки (включительно).</summary>
        public DateTime ValidUntil
        {
            get { return _validUntil; }
            set { _validUntil = value; }
        }

        /// <summary>Стоимость карточки, руб.</summary>
        public decimal Cost
        {
            get { return _cost; }
            set
            {
                if (value < 0m)
                {
                    throw new ArgumentException("Стоимость карточки не может быть отрицательной.", nameof(value));
                }
                _cost = value;
            }
        }

        /// <summary>Осталось посещений по карточке (-1 — безлимит).</summary>
        public int RemainingVisits
        {
            get
            {
                if (_visitsTotal == 0)
                {
                    return -1;
                }
                return Math.Max(0, _visitsTotal - _visitsUsed);
            }
        }

        /// <summary>Карточка просрочена (сегодня позже даты окончания действия).</summary>
        public bool IsExpired
        {
            get { return DateTime.Today > _validUntil; }
        }

        /// <summary>Все посещения по карточке использованы.</summary>
        public bool IsExhausted
        {
            get { return _visitsTotal > 0 && _visitsUsed >= _visitsTotal; }
        }

        /// <summary>Карточка действует (не просрочена и не исчерпана).</summary>
        public bool IsActive
        {
            get { return !IsExpired && !IsExhausted; }
        }

        /// <summary>Текстовое состояние карточки для отображения в таблице.</summary>
        public string StatusText
        {
            get
            {
                if (IsExpired)
                {
                    return "Истекла";
                }
                if (IsExhausted)
                {
                    return "Исчерпана";
                }
                return "Активна";
            }
        }

        /// <summary>Текст «использовано / всего» (или «Безлимит»).</summary>
        public string VisitsText
        {
            get
            {
                return _visitsTotal == 0
                    ? "Безлимит"
                    : _visitsUsed + " / " + _visitsTotal;
            }
        }

        /// <summary>
        /// Конструктор абонементной карточки.
        /// </summary>
        /// <param name="id">Порядковый номер карточки.</param>
        /// <param name="clientFullName">ФИО клиента.</param>
        /// <param name="serviceName">Название услуги.</param>
        /// <param name="visitsTotal">Количество посещений (0 — безлимит).</param>
        /// <param name="validDays">Срок действия в днях от текущей даты.</param>
        /// <param name="cost">Стоимость карточки, руб.</param>
        public SubscriptionCard(int id, string clientFullName, string serviceName,
                                int visitsTotal, int validDays, decimal cost)
        {
            Id = id;
            ClientFullName = clientFullName;
            ServiceName = serviceName;
            _purchaseDate = DateTime.Today;
            VisitsTotal = visitsTotal;
            _visitsUsed = 0;
            ValidUntil = DateTime.Today.AddDays(validDays);
            Cost = cost;
        }

        /// <summary>Пустой конструктор — необходим для сериализации данных.</summary>
        public SubscriptionCard()
        {
        }

        /// <summary>
        /// Отмечает одно посещение по карточке.
        /// Бросает исключение, если карточка истекла или посещения исчерпаны.
        /// </summary>
        public void UseVisit()
        {
            if (IsExpired)
            {
                throw new InvalidOperationException(
                    "Срок действия карточки истек " + ValidUntil.ToString("dd.MM.yyyy") + ".");
            }
            if (IsExhausted)
            {
                throw new InvalidOperationException(
                    "Все посещения по карточке использованы.");
            }
            _visitsUsed++;
        }

        /// <summary>
        /// Строковое представление карточки для выпадающих списков.
        /// </summary>
        public override string ToString()
        {
            return "№" + Id + " — " + ClientFullName + " — " + ServiceName +
                   " (" + VisitsText + ", до " + ValidUntil.ToString("dd.MM.yyyy") + ")";
        }
    }
}

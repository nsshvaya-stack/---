using System;

namespace PoolSystem.Models
{
    /// <summary>
    /// Класс «Продажа» — запись о продаже услуги клиенту (журнал продаж).
    /// Дополнительный класс проекта: не входит в иерархию классов,
    /// но фиксирует условия сделки на момент ее совершения (аналог чека).
    /// </summary>
    public class Sale
    {
        private DateTime _date;
        private string _clientFullName;
        private string _clientCategory;
        private string _serviceName;
        private string _serviceType;
        private decimal _basePrice;
        private decimal _discountRate;
        private decimal _finalPrice;

        /// <summary>Дата и время продажи.</summary>
        public DateTime Date
        {
            get { return _date; }
            set { _date = value; }
        }

        /// <summary>ФИО клиента на момент продажи.</summary>
        public string ClientFullName
        {
            get { return _clientFullName; }
            set { _clientFullName = value; }
        }

        /// <summary>Категория клиента на момент продажи.</summary>
        public string ClientCategory
        {
            get { return _clientCategory; }
            set { _clientCategory = value; }
        }

        /// <summary>Название проданной услуги.</summary>
        public string ServiceName
        {
            get { return _serviceName; }
            set { _serviceName = value; }
        }

        /// <summary>Тип проданной услуги.</summary>
        public string ServiceType
        {
            get { return _serviceType; }
            set { _serviceType = value; }
        }

        /// <summary>Базовая стоимость услуги до применения скидки, руб.</summary>
        public decimal BasePrice
        {
            get { return _basePrice; }
            set { _basePrice = value; }
        }

        /// <summary>Величина предоставленной скидки (доля от 0 до 1).</summary>
        public decimal DiscountRate
        {
            get { return _discountRate; }
            set { _discountRate = value; }
        }

        /// <summary>Итоговая сумма продажи с учетом скидки, руб.</summary>
        public decimal FinalPrice
        {
            get { return _finalPrice; }
            set { _finalPrice = value; }
        }

        /// <summary>
        /// Конструктор класса. Создает запись о продаже на основе данных клиента и услуги.
        /// Скидка вычисляется полиморфным вызовом виртуального метода клиента.
        /// </summary>
        /// <param name="client">Клиент, покупающий услугу.</param>
        /// <param name="service">Продаваемая услуга.</param>
        /// <param name="date">Дата и время продажи.</param>
        /// <exception cref="ArgumentNullException">Клиент или услуга не заданы.</exception>
        public Sale(Client client, Service service, DateTime date)
        {
            if (client == null)
            {
                throw new ArgumentNullException(nameof(client), "Клиент не выбран.");
            }
            if (service == null)
            {
                throw new ArgumentNullException(nameof(service), "Услуга не выбрана.");
            }

            // Фиксация условий сделки на момент продажи
            Date = date;
            ClientFullName = client.FullName;
            ClientCategory = client.Category;
            ServiceName = service.Name;
            ServiceType = service.ServiceType;
            BasePrice = service.BasePrice;

            // Полиморфизм: величина скидки зависит от конкретного типа клиента
            _discountRate = client.GetDiscount();
            _finalPrice = Math.Round(service.BasePrice * (1m - _discountRate), 2);
        }

        /// <summary>Пустой конструктор — необходим для сериализации данных.</summary>
        public Sale()
        {
        }

        /// <summary>
        /// Строковое представление продажи для журналов и отчетов.
        /// </summary>
        public override string ToString()
        {
            return Date.ToString("dd.MM.yyyy HH:mm") + " | " + ClientFullName + " | " +
                   ServiceName + " | " + FinalPrice.ToString("0.00") + " руб.";
        }
    }
}

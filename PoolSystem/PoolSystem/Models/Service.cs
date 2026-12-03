using System;

namespace PoolSystem.Models
{
    /// <summary>
    /// Класс «Услуга» — услуга, предоставляемая бассейном
    /// (разовое посещение, абонемент, занятие с тренером, прокат и т. п.).
    /// </summary>
    public class Service
    {
        private string _name;
        private string _serviceType;
        private decimal _basePrice;

        /// <summary>Название услуги.</summary>
        public string Name
        {
            get { return _name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Название услуги не может быть пустым.", nameof(value));
                }
                _name = value.Trim();
            }
        }

        /// <summary>Тип услуги («Посещение», «Абонемент», «Услуга», «Прокат»).</summary>
        public string ServiceType
        {
            get { return _serviceType; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Тип услуги не может быть пустым.", nameof(value));
                }
                _serviceType = value.Trim();
            }
        }

        /// <summary>Базовая стоимость услуги (без скидки), руб.</summary>
        public decimal BasePrice
        {
            get { return _basePrice; }
            set
            {
                if (value < 0m)
                {
                    throw new ArgumentException("Цена услуги не может быть отрицательной.", nameof(value));
                }
                _basePrice = value;
            }
        }

        /// <summary>
        /// Конструктор класса.
        /// </summary>
        /// <param name="name">Название услуги.</param>
        /// <param name="serviceType">Тип услуги.</param>
        /// <param name="basePrice">Базовая стоимость, руб.</param>
        public Service(string name, string serviceType, decimal basePrice)
        {
            Name = name;
            ServiceType = serviceType;
            BasePrice = basePrice;
        }

        /// <summary>Пустой конструктор — необходим для сериализации данных.</summary>
        public Service()
        {
        }

        /// <summary>
        /// Строковое представление услуги для выпадающих списков.
        /// </summary>
        public override string ToString()
        {
            return Name + " — " + BasePrice.ToString("0.00") + " руб.";
        }
    }
}

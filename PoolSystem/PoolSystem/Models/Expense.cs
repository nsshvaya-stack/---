using System;

namespace PoolSystem.Models
{
    /// <summary>
    /// Класс «Расход» — операционные затраты бассейна
    /// (коммунальные платежи, закупка химикатов, обслуживание оборудования и т. п.).
    /// </summary>
    public class Expense
    {
        private string _purpose;
        private decimal _amount;
        private DateTime _date;

        /// <summary>Назначение расхода.</summary>
        public string Purpose
        {
            get { return _purpose; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Назначение расхода не может быть пустым.", nameof(value));
                }
                _purpose = value.Trim();
            }
        }

        /// <summary>Сумма расхода, руб.</summary>
        public decimal Amount
        {
            get { return _amount; }
            set
            {
                if (value <= 0m)
                {
                    throw new ArgumentException("Сумма расхода должна быть положительной.", nameof(value));
                }
                _amount = value;
            }
        }

        /// <summary>Дата осуществления расхода.</summary>
        public DateTime Date
        {
            get { return _date; }
            set { _date = value; }
        }

        /// <summary>
        /// Конструктор класса.
        /// </summary>
        /// <param name="purpose">Назначение расхода.</param>
        /// <param name="amount">Сумма расхода, руб.</param>
        /// <param name="date">Дата расхода.</param>
        public Expense(string purpose, decimal amount, DateTime date)
        {
            Purpose = purpose;
            Amount = amount;
            Date = date;
        }

        /// <summary>Пустой конструктор — необходим для сериализации данных.</summary>
        public Expense()
        {
        }

        /// <summary>
        /// Строковое представление расхода для списков и отчетов.
        /// </summary>
        public override string ToString()
        {
            return Date.ToString("dd.MM.yyyy") + " | " + Purpose + " | " +
                   Amount.ToString("0.00") + " руб.";
        }
    }
}

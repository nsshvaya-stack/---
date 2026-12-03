using System;
using System.Text.Json.Serialization;
using PoolSystem.Data;

namespace PoolSystem.Models
{
    /// <summary>
    /// Абстрактный базовый класс «Клиент» — посетитель бассейна.
    /// Реализует концепцию абстракции: объект базового класса нельзя создать
    /// напрямую, только через одного из потомков (Студент, Сотрудник, Сторонний посетитель).
    /// </summary>
    [JsonConverter(typeof(ClientJsonConverter))]
    public abstract class Client
    {
        // Инкапсуляция: внутренние поля скрыты от внешнего кода
        private string _fullName;
        private readonly string _category;

        /// <summary>
        /// Полное имя клиента (ФИО).
        /// </summary>
        /// <exception cref="ArgumentException">Имя не может быть пустым.</exception>
        public string FullName
        {
            get { return _fullName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("ФИО клиента не может быть пустым.", nameof(value));
                }
                _fullName = value.Trim();
            }
        }

        /// <summary>
        /// Категория клиента (задается в конструкторе класса-наследника, только для чтения).
        /// </summary>
        public string Category
        {
            get { return _category; }
        }

        /// <summary>
        /// Конструктор базового класса.
        /// </summary>
        /// <param name="fullName">ФИО клиента.</param>
        /// <param name="category">Категория клиента.</param>
        protected Client(string fullName, string category)
        {
            FullName = fullName;
            _category = category;
        }

        /// <summary>
        /// Виртуальный метод: возвращает величину скидки клиента (доля от 0 до 1).
        /// Реализация полиморфизма — в классах-наследниках метод переопределяется.
        /// </summary>
        /// <returns>Скидка по умолчанию (0 — без скидки).</returns>
        public virtual decimal GetDiscount()
        {
            return 0m;
        }

        /// <summary>
        /// Строковое представление клиента для списков и журналов.
        /// </summary>
        public override string ToString()
        {
            return FullName + " (" + Category + ")";
        }
    }
}

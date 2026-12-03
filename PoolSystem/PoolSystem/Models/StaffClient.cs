using System;

namespace PoolSystem.Models
{
    /// <summary>
    /// Класс «Сотрудник ПолесГУ» — потомок класса <see cref="Client"/>.
    /// Сотрудникам университета предоставлена скидка 20 %.
    /// </summary>
    public class StaffClient : Client
    {
        /// <summary>Название категории клиента (используется при сериализации и в списках).</summary>
        public const string CategoryName = "Сотрудник ПолесГУ";

        /// <summary>Величина скидки сотрудника (доля от 0 до 1).</summary>
        public const decimal DiscountValue = 0.20m;

        /// <summary>
        /// Конструктор класса.
        /// </summary>
        /// <param name="fullName">ФИО сотрудника.</param>
        public StaffClient(string fullName)
            : base(fullName, CategoryName)
        {
        }

        /// <summary>
        /// Переопределенный виртуальный метод: скидка сотрудника составляет 20 %.
        /// </summary>
        /// <returns>Величина скидки.</returns>
        public override decimal GetDiscount()
        {
            return DiscountValue;
        }
    }
}

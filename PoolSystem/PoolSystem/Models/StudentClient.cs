using System;

namespace PoolSystem.Models
{
    /// <summary>
    /// Класс «Студент ПолесГУ» — потомок класса <see cref="Client"/>.
    /// Студентам университета предоставлена скидка 30 %.
    /// </summary>
    public class StudentClient : Client
    {
        /// <summary>Название категории клиента (используется при сериализации и в списках).</summary>
        public const string CategoryName = "Студент ПолесГУ";

        /// <summary>Величина скидки студента (доля от 0 до 1).</summary>
        public const decimal DiscountValue = 0.30m;

        /// <summary>
        /// Конструктор класса.
        /// </summary>
        /// <param name="fullName">ФИО студента.</param>
        public StudentClient(string fullName)
            : base(fullName, CategoryName)
        {
        }

        /// <summary>
        /// Переопределенный виртуальный метод: скидка студента составляет 30 %.
        /// </summary>
        /// <returns>Величина скидки.</returns>
        public override decimal GetDiscount()
        {
            return DiscountValue;
        }
    }
}

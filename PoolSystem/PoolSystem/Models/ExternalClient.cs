using System;

namespace PoolSystem.Models
{
    /// <summary>
    /// Класс «Сторонний посетитель» — потомок класса <see cref="Client"/>.
    /// Посетители, не относящиеся к университету, платят полную стоимость услуги.
    /// </summary>
    public class ExternalClient : Client
    {
        /// <summary>Название категории клиента (используется при сериализации и в списках).</summary>
        public const string CategoryName = "Сторонний посетитель";

        /// <summary>Величина скидки стороннего посетителя (скидка не предоставляется).</summary>
        public const decimal DiscountValue = 0m;

        /// <summary>
        /// Конструктор класса.
        /// </summary>
        /// <param name="fullName">ФИО посетителя.</param>
        public ExternalClient(string fullName)
            : base(fullName, CategoryName)
        {
        }

        /// <summary>
        /// Переопределенный виртуальный метод: для сторонних посетителей скидка не предоставляется.
        /// </summary>
        /// <returns>Величина скидки (0).</returns>
        public override decimal GetDiscount()
        {
            return DiscountValue;
        }
    }
}

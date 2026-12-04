using System;
using System.Text;
using PoolSystem.Models;

namespace PoolSystem.Analytics
{
    /// <summary>
    /// Формирует текст кассового чека по продаже. Чек является пропуском
    /// посетителя бассейна: распечатывается и выдается вместе с оплатой.
    /// </summary>
    public static class ReceiptBuilder
    {
        /// <summary>Ширина чека в символах (моноширинный шрифт).</summary>
        private const int Width = 40;

        /// <summary>
        /// Возвращает текст чека по продаже.
        /// </summary>
        /// <param name="sale">Продажа, по которой формируется чек.</param>
        /// <param name="number">Порядковый номер чека.</param>
        /// <param name="cashier">Фамилия или роль кассира.</param>
        public static string BuildReceipt(Sale sale, int number, string cashier)
        {
            if (sale == null)
            {
                throw new ArgumentNullException("sale");
            }
            if (number <= 0)
            {
                throw new ArgumentOutOfRangeException("number");
            }

            string thick = new string('=', Width);
            string thin = new string('-', Width);

            StringBuilder builder = new StringBuilder();
            builder.AppendLine(thick);
            builder.AppendLine(Center("БАССЕЙН «ПОЛЕСГУ»"));
            builder.AppendLine(Center("УО «Полесский государственный"));
            builder.AppendLine(Center("университет»"));
            builder.AppendLine(Center("г. Пинск"));
            builder.AppendLine(thick);
            builder.AppendLine("ЧЕК № " + number.ToString("D6"));
            builder.AppendLine("Дата:    " + sale.Date.ToString("dd.MM.yyyy HH:mm"));
            builder.AppendLine("Кассир:  " + cashier);
            builder.AppendLine(thin);
            builder.AppendLine("Клиент:    " + sale.ClientFullName);
            builder.AppendLine("Категория:  " + sale.ClientCategory);
            builder.AppendLine("Услуга:     " + sale.ServiceName);
            builder.AppendLine(thin);

            decimal discount = sale.BasePrice - sale.FinalPrice;
            builder.AppendLine(Row("Цена:", sale.BasePrice.ToString("0.00") + " руб."));
            if (sale.DiscountRate > 0m)
            {
                string percent = (sale.DiscountRate * 100m).ToString("0") + " %";
                builder.AppendLine(Row("Скидка " + percent + ":", "-" + discount.ToString("0.00") + " руб."));
            }
            else
            {
                builder.AppendLine(Row("Скидка:", "нет"));
            }
            builder.AppendLine(Row("ИТОГО К ОПЛАТЕ:", sale.FinalPrice.ToString("0.00") + " руб."));
            builder.AppendLine(thin);
            builder.AppendLine("Чек является пропуском в водную зону");
            builder.AppendLine("и действителен в день оплаты.");
            builder.AppendLine(Center("Спасибо за визит!"));
            builder.Append(thick);
            return builder.ToString();
        }

        /// <summary>Выравнивает текст по центру строки шириной Width.</summary>
        private static string Center(string text)
        {
            if (text.Length >= Width)
            {
                return text;
            }
            int left = (Width - text.Length) / 2;
            return new string(' ', left) + text;
        }

        /// <summary>Строка чека: левая часть и правая часть у края.</summary>
        private static string Row(string left, string right)
        {
            if (left.Length + right.Length >= Width)
            {
                return left + " " + right;
            }
            return left.PadRight(Width - right.Length) + right;
        }
    }
}
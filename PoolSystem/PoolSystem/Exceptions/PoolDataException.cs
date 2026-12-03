using System;

namespace PoolSystem.Exceptions
{
    /// <summary>
    /// Пользовательское исключение для ошибок работы с файлом данных.
    /// Позволяет отделить ошибки данных от системных и выводить
    /// пользователю понятные сообщения на русском языке.
    /// </summary>
    public class PoolDataException : Exception
    {
        /// <summary>
        /// Конструктор класса с сообщением об ошибке.
        /// </summary>
        /// <param name="message">Описание ошибки.</param>
        public PoolDataException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// Конструктор класса с сообщением об ошибке и внутренним исключением.
        /// </summary>
        /// <param name="message">Описание ошибки.</param>
        /// <param name="innerException">Исключение-причина.</param>
        public PoolDataException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}

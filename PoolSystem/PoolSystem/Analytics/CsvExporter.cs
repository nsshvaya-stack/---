using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using PoolSystem.Exceptions;

namespace PoolSystem.Analytics
{
    /// <summary>
    /// Класс «Экспорт в CSV» — выгружает табличные данные в текстовый файл
    /// формата CSV (разделитель «;», кодировка UTF-8 с меткой BOM),
    /// который корректно открывается русскоязычной версией Microsoft Excel.
    /// </summary>
    public static class CsvExporter
    {
        /// <summary>Разделение полей в выгружаемом файле.</summary>
        private const char Separator = ';';

        /// <summary>
        /// Выгружает таблицу в CSV-файл.
        /// </summary>
        /// <param name="path">Полный путь создаваемого файла.</param>
        /// <param name="headers">Заголовки столбцов.</param>
        /// <param name="rows">Строки данных (массив ячеек в порядке заголовков).</param>
        /// <exception cref="PoolDataException">Не удалось записать файл.</exception>
        public static void Export(string path, string[] headers, IEnumerable<string[]> rows)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                throw new ArgumentException("Не указан путь файла выгрузки.", nameof(path));
            }
            if (headers == null || headers.Length == 0)
            {
                throw new ArgumentException("Не заданы заголовки столбцов.", nameof(headers));
            }

            try
            {
                StringBuilder builder = new StringBuilder();
                builder.AppendLine(JoinRow(headers));

                if (rows != null)
                {
                    foreach (string[] row in rows)
                    {
                        builder.AppendLine(JoinRow(row));
                    }
                }

                // UTF-8 с меткой BOM — иначе Excel открывает кириллицу «кракозябрами»
                File.WriteAllText(path, builder.ToString(), new UTF8Encoding(true));
            }
            catch (IOException ex)
            {
                throw new PoolDataException("Не удалось выгрузить данные в файл.", ex);
            }
            catch (UnauthorizedAccessException ex)
            {
                throw new PoolDataException("Файл занят или недоступен для записи.", ex);
            }
        }

        /// <summary>Собирает одну строку CSV с экранированием служебных символов.</summary>
        private static string JoinRow(string[] cells)
        {
            StringBuilder builder = new StringBuilder();
            for (int i = 0; i < cells.Length; i++)
            {
                if (i > 0)
                {
                    builder.Append(Separator);
                }
                builder.Append(Escape(cells[i]));
            }
            return builder.ToString();
        }

        /// <summary>
        /// Экранирует значение: кавычки удваиваются, а строки со служебными
        /// символами («;», кавычка, перевод строки) заключаются в двойные кавычки.
        /// </summary>
        private static string Escape(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return string.Empty;
            }

            bool needQuotes = value.IndexOf(Separator) >= 0 ||
                              value.IndexOf('"') >= 0 ||
                              value.IndexOf('\n') >= 0 ||
                              value.IndexOf('\r') >= 0;

            string escaped = value.Replace("\"", "\"\"");
            return needQuotes ? "\"" + escaped + "\"" : escaped;
        }
    }
}

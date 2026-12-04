using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace PoolSystem.Analytics
{
    /// <summary>
    /// Класс «Построитель диаграмм» — рисует столбчатые и круговые диаграммы
    /// средствами GDI+ (без сторонних библиотек). Методы статические и ничего
    /// не хранят: получают область рисования, подписи и значения, поэтому
    /// легко используются в обработчиках события Paint любых панелей.
    /// </summary>
    public static class ChartRenderer
    {
        /// <summary>Акцентный цвет приложения (темно-синий).</summary>
        public static readonly Color AccentColor = Color.FromArgb(15, 118, 110);

        /// <summary>Палитра секторов круговой диаграммы.</summary>
        public static readonly Color[] PiePalette =
        {
            Color.FromArgb(15, 118, 110),
            Color.FromArgb(70, 130, 180),
            Color.FromArgb(46, 139, 87),
            Color.FromArgb(205, 133, 63),
            Color.FromArgb(153, 102, 180),
            Color.FromArgb(178, 34, 34),
            Color.FromArgb(95, 158, 160),
            Color.FromArgb(128, 128, 128)
        };

        /// <summary>
        /// Рисует столбчатую диаграмму с подписями значений и сеткой.
        /// </summary>
        /// <param name="g">Канвас рисования панели.</param>
        /// <param name="area">Область панели (ClientRectangle).</param>
        /// <param name="title">Заголовок диаграммы.</param>
        /// <param name="labels">Подписи столбцов (например, месяцы).</param>
        /// <param name="values">Значения столбцов.</param>
        /// <param name="barColor">Цвет столбцов.</param>
        public static void DrawBarChart(Graphics g, Rectangle area, string title,
                                        string[] labels, decimal[] values, Color barColor)
        {
            if (g == null || labels == null || values == null || labels.Length != values.Length)
            {
                return;
            }

            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            g.Clear(Color.White);

            Color gridColor = Color.FromArgb(225, 229, 236);
            using (Font titleFont = new Font("Segoe UI", 11F, FontStyle.Bold))
            using (Font labelFont = new Font("Segoe UI", 8.25F))
            using (Font valueFont = new Font("Segoe UI", 8.25F, FontStyle.Bold))
            using (Brush textBrush = new SolidBrush(AccentColor))
            using (Brush gridBrush = new SolidBrush(gridColor))
            using (Brush barBrush = new SolidBrush(barColor))
            using (StringFormat center = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            })
            {
                // Заголовок
                g.DrawString(title, titleFont, textBrush,
                             new RectangleF(area.X, area.Y + 4, area.Width, 24), center);

                if (labels.Length == 0)
                {
                    DrawEmptyHint(g, area, labelFont, textBrush);
                    return;
                }

                decimal maxValue = 0m;
                foreach (decimal value in values)
                {
                    if (value > maxValue)
                    {
                        maxValue = value;
                    }
                }
                maxValue = NiceMax(maxValue);

                // Область построения: отступы под оси и подписи
                Rectangle plot = new Rectangle(
                    area.X + 64, area.Y + 36,
                    area.Width - 84, area.Height - 84);

                // Сетка и подписи оси Y (4 деления)
                for (int i = 0; i <= 4; i++)
                {
                    int y = plot.Bottom - (int)((long)plot.Height * i / 4);
                    g.DrawLine(new Pen(gridColor), plot.Left, y, plot.Right, y);

                    decimal gridValue = maxValue * i / 4m;
                    g.DrawString(FormatShort(gridValue), labelFont,
                                 new SolidBrush(Color.FromArgb(102, 120, 117)),
                                 plot.Left - 8, y,
                                 new StringFormat
                                 {
                                     Alignment = StringAlignment.Far,
                                     LineAlignment = StringAlignment.Center
                                 });
                }

                // Оси
                using (Pen axisPen = new Pen(Color.FromArgb(150, 158, 172)))
                {
                    g.DrawLine(axisPen, plot.Left, plot.Top, plot.Left, plot.Bottom);
                    g.DrawLine(axisPen, plot.Left, plot.Bottom, plot.Right, plot.Bottom);
                }

                // Столбцы
                float slot = (float)plot.Width / labels.Length;
                float barWidth = slot * 0.62f;

                for (int i = 0; i < labels.Length; i++)
                {
                    float barHeight = maxValue == 0m
                        ? 0f
                        : (float)((double)values[i] / (double)maxValue * plot.Height);
                    RectangleF bar = new RectangleF(
                        plot.Left + slot * i + (slot - barWidth) / 2f,
                        plot.Bottom - barHeight,
                        barWidth, barHeight);

                    if (barHeight > 0.5f)
                    {
                        g.FillRectangle(barBrush, bar);
                    }

                    // Значение над столбцом
                    if (values[i] > 0m)
                    {
                        g.DrawString(FormatShort(values[i]), valueFont, textBrush,
                                     bar.X + bar.Width / 2f, bar.Y - 16, center);
                    }

                    // Подпись под столбцом
                    g.DrawString(labels[i], labelFont,
                                 new SolidBrush(Color.FromArgb(102, 120, 117)),
                                 plot.Left + slot * i + slot / 2f, plot.Bottom + 6, center);
                }
            }
        }

        /// <summary>
        /// Рисует круговую диаграмму с легендой справа.
        /// </summary>
        /// <param name="g">Канвас рисования панели.</param>
        /// <param name="area">Область панели (ClientRectangle).</param>
        /// <param name="title">Заголовок диаграммы.</param>
        /// <param name="labels">Подписи секторов (например, названия услуг).</param>
        /// <param name="values">Значения секторов.</param>
        public static void DrawPieChart(Graphics g, Rectangle area, string title,
                                        string[] labels, decimal[] values)
        {
            if (g == null || labels == null || values == null || labels.Length != values.Length)
            {
                return;
            }

            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            g.Clear(Color.White);

            using (Font titleFont = new Font("Segoe UI", 11F, FontStyle.Bold))
            using (Font labelFont = new Font("Segoe UI", 8.25F))
            using (Brush textBrush = new SolidBrush(AccentColor))
            using (StringFormat center = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            })
            {
                g.DrawString(title, titleFont, textBrush,
                             new RectangleF(area.X, area.Y + 4, area.Width, 24), center);

                decimal total = 0m;
                foreach (decimal value in values)
                {
                    if (value > 0m)
                    {
                        total += value;
                    }
                }

                if (total == 0m)
                {
                    DrawEmptyHint(g, area, labelFont, textBrush);
                    return;
                }

                // Круг диаграммы слева, легенда справа
                int pieSize = Math.Min(area.Height - 70, (area.Width * 2) / 5);
                Rectangle pie = new Rectangle(
                    area.X + 16, area.Y + 40 + (area.Height - 70 - pieSize) / 2,
                    pieSize, pieSize);

                float startAngle = -90f;
                for (int i = 0; i < values.Length; i++)
                {
                    if (values[i] <= 0m)
                    {
                        continue;
                    }

                    float sweep = (float)((double)values[i] / (double)total * 360.0);
                    using (Brush sliceBrush = new SolidBrush(PiePalette[i % PiePalette.Length]))
                    {
                        g.FillPie(sliceBrush, pie, startAngle, sweep);
                    }
                    using (Pen linePen = new Pen(Color.White, 1.5f))
                    {
                        g.DrawPie(linePen, pie, startAngle, sweep);
                    }
                    startAngle += sweep;
                }

                // Легенда
                int legendX = pie.Right + 20;
                int legendY = pie.Y;
                int rowHeight = 22;

                for (int i = 0; i < labels.Length && values[i] > 0m; i++)
                {
                    if (legendY + rowHeight > area.Bottom)
                    {
                        break;
                    }

                    using (Brush legendBrush = new SolidBrush(PiePalette[i % PiePalette.Length]))
                    {
                        g.FillRectangle(legendBrush, legendX, legendY + 4, 12, 12);
                    }

                    double percent = (double)values[i] / (double)total * 100.0;
                    string legendText = Truncate(labels[i], 18) + " — " +
                                        percent.ToString("0.0") + "%";

                    g.DrawString(legendText, labelFont,
                                 new SolidBrush(Color.FromArgb(33, 61, 57)),
                                 legendX + 18, legendY);
                    legendY += rowHeight;
                }
            }
        }

        /// <summary>Сообщение «нет данных» по центру области.</summary>
        private static void DrawEmptyHint(Graphics g, Rectangle area, Font font, Brush brush)
        {
            using (StringFormat center = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            })
            {
                g.DrawString("Нет данных за выбранный период", font, brush,
                             new RectangleF(area.X, area.Y + area.Height / 2 - 12, area.Width, 24),
                             center);
            }
        }

        /// <summary>Округляет максимум вверх до «удобного» значения для сетки.</summary>
        private static decimal NiceMax(decimal maxValue)
        {
            if (maxValue <= 0m)
            {
                return 1m;
            }

            decimal magnitude = 1m;
            while (magnitude * 10m < maxValue)
            {
                magnitude *= 10m;
            }
            return Math.Ceiling(maxValue / magnitude) * magnitude;
        }

        /// <summary>Краткое представление числа для подписей (1234 → «1,2 тыс.»).</summary>
        private static string FormatShort(decimal value)
        {
            if (value >= 1000m)
            {
                return (value / 1000m).ToString("0.#") + " тыс.";
            }
            return value.ToString("0.#");
        }

        /// <summary>Обрезает длинную подпись с многоточием.</summary>
        private static string Truncate(string text, int maxLength)
        {
            if (string.IsNullOrEmpty(text) || text.Length <= maxLength)
            {
                return text;
            }
            return text.Substring(0, maxLength - 1) + "…";
        }
    }
}

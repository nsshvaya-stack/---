using System;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using PoolSystem.Analytics;
using PoolSystem.Data;
using PoolSystem.Models;

namespace PoolSystem.Forms
{
    /// <summary>
    /// Окно чека по продаже: просмотр, печать и сохранение в файл.
    /// Чек выдается посетителю бассейна вместе с оплатой и служит
    /// пропуском в водную зону.
    /// </summary>
    public partial class ReceiptForm : Form
    {
        private readonly Sale _sale;
        private readonly int _number;

        /// <summary>Создает окно чека по указанной продаже.</summary>
        /// <param name="sale">Продажа.</param>
        /// <param name="number">Порядковый номер чека.</param>
        public ReceiptForm(Sale sale, int number)
        {
            InitializeComponent();
            _sale = sale;
            _number = number;

            txtReceipt.Text = ReceiptBuilder.BuildReceipt(sale, number, AuditLogger.CurrentUser);
            Text = "Чек № " + _number.ToString("D6");

            AuditLogger.Log("Сформирован чек",
                            "№ " + _number.ToString("D6") + ", " + sale.ClientFullName +
                            ", " + sale.ServiceName + ", " + sale.FinalPrice.ToString("0.00") + " руб.");
        }

        /// <summary>Печатает чек на принтере (с выбором принтера).</summary>
        private void btnPrint_Click(object sender, EventArgs e)
        {
            using (PrintDialog printerDialog = new PrintDialog())
            using (PrintDocument document = new PrintDocument())
            {
                document.DocumentName = "Чек № " + _number.ToString("D6");
                document.PrintPage += PrintPageHandler;
                printerDialog.Document = document;

                if (printerDialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    document.Print();
                    AuditLogger.Log("Чек напечатан", "№ " + _number.ToString("D6"));
                    MessageBox.Show(this, "Чек отправлен на печать.",
                                    "Подтверждение действия",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, "Не удалось напечатать чек: " + ex.Message,
                                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        /// <summary>Отрисовка страницы чека моноширинным шрифтом.</summary>
        private void PrintPageHandler(object sender, PrintPageEventArgs e)
        {
            using (Font font = new Font("Consolas", 10F))
            using (StringFormat format = new StringFormat(StringFormatFlags.NoWrap))
            {
                RectangleF area = new RectangleF(40, 40,
                                                 e.PageBounds.Width - 80,
                                                 e.PageBounds.Height - 80);
                e.Graphics.DrawString(txtReceipt.Text, font, Brushes.Black, area, format);
            }
        }

        /// <summary>Сохраняет чек в текстовый файл.</summary>
        private void btnSave_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "Текстовый файл (*.txt)|*.txt";
                dialog.FileName = "chek_" + _number.ToString("D6") + ".txt";
                dialog.Title = "Сохранить чек";

                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    File.WriteAllText(dialog.FileName, txtReceipt.Text, Encoding.UTF8);
                    AuditLogger.Log("Чек сохранен в файл", dialog.FileName);
                    MessageBox.Show(this, "Чек сохранен в файл:\n" + dialog.FileName,
                                    "Подтверждение действия",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (IOException ex)
                {
                    MessageBox.Show(this, "Ошибка сохранения файла: " + ex.Message,
                                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        /// <summary>Закрывает окно чека.</summary>
        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
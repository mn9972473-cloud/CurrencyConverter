using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverter
{
    // الشاشة الأم: كل الشاشات الفرعية ترث منها (وراثة Inheritance)
    public class BasePage : Form
    {
        // رمز مخفي قبل الأرقام داخل النص العربي: تبقى الأرقام 123 ولا ينعكس التاريخ
        protected const string Ltr = "\u200E";

        public BasePage()
        {
            FormBorderStyle = FormBorderStyle.None;
            RightToLeft = RightToLeft.Yes;
            Font = new Font("Segoe UI", 10F);
            BackColor = Color.FromArgb(243, 246, 250);
            ClientSize = new Size(770, 600);
        }

        // كل شاشة تعيد كتابتها لتحميل بياناتها (تعدد الأشكال Polymorphism)
        public virtual void LoadData()
        {
        }

        public static void ShowMessage(string text)
        {
            MessageBox.Show(text, "نظام تحويل العملات", MessageBoxButtons.OK, MessageBoxIcon.Information,
                MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
        }

        // تنسيق موحد لجدولي الأسعار والمفضلة
        protected void StyleGrid(DataGridView grid)
        {
            grid.AutoGenerateColumns = false;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(23, 55, 94);
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(23, 55, 94);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(215, 230, 250);
            grid.DefaultCellStyle.SelectionForeColor = Color.Black;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(232, 238, 247);
        }
    }
}

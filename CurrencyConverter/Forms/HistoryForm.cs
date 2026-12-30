using System;
using System.Linq;
using System.Windows.Forms.DataVisualization.Charting;

namespace CurrencyConverter
{
    public partial class HistoryForm : BasePage
    {
        private RatesArchive archive;

        public HistoryForm(RatesArchive archive)
        {
            InitializeComponent();
            this.archive = archive;
        }

        public override void LoadData()
        {
            if (archive.IsEmpty)
            {
                statsLabel.Text = "لا توجد أسعار. استورد ملفات JSON من شاشة أسعار العملات.";
                return;
            }

            // صيغة عرض التاريخ من الخاصية FormatString = dd-MM-yyyy
            foreach (DateTime date in archive.GetDates())
            {
                fromComboBox.Items.Add(date);
                toComboBox.Items.Add(date);
            }
            fromComboBox.SelectedIndex = 0;                          // أقدم يوم
            toComboBox.SelectedIndex = toComboBox.Items.Count - 1;   // أحدث يوم

            currencyComboBox.Items.AddRange(archive.GetCodesWithoutDollar().ToArray());
            currencyComboBox.SelectedItem = "ILS";
        }

        private void showButton_Click(object sender, EventArgs e)
        {
            Series series = ratesChart.Series[0];
            series.Points.Clear();
            statsLabel.Text = "";

            if (fromComboBox.SelectedItem == null || currencyComboBox.SelectedItem == null)
            {
                ShowMessage("اختر الفترة والعملة أولاً");
                return;
            }

            DateTime from = (DateTime)fromComboBox.SelectedItem;
            DateTime to = (DateTime)toComboBox.SelectedItem;
            if (from > to)
            {
                ShowMessage("تاريخ البداية يجب أن يكون قبل تاريخ النهاية");
                return;
            }

            RateHistory history = archive.GetHistory(currencyComboBox.Text, from, to);
            if (history.Points.Count == 0)
            {
                ShowMessage("لا توجد بيانات لهذه العملة في الفترة المحددة");
                return;
            }

            // المحور الأفقي: التاريخ، والمحور الرأسي: السعر لكل دولار
            foreach (RatePoint point in history.Points)
                series.Points.AddXY(point.Date, point.Rate);

            // تسمية لكل يوم، ومع الفترات الطويلة حوالي 10 تسميات فقط
            int days = (history.Points.Last().Date - history.Points.First().Date).Days;
            ratesChart.ChartAreas[0].AxisX.Interval = Math.Max(1, days / 10);

            statsLabel.Text = "عدد الأيام: " + Ltr + history.Points.Count +
                              "    |    أدنى: " + Ltr + history.Lowest.ToString("F4") +
                              "    |    أعلى: " + Ltr + history.Highest.ToString("F4") +
                              "    |    المتوسط: " + Ltr + history.Average.ToString("F4");
        }
    }
}

using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace CurrencyConverter
{
    public partial class RatesForm : BasePage
    {
        private RatesArchive archive;

        public RatesForm(RatesArchive archive)
        {
            InitializeComponent();
            StyleGrid(ratesGrid);
            rateColumn.DefaultCellStyle.Format = Ltr + "0.0000"; // أربع منازل عشرية
            this.archive = archive;
        }

        // تعبئة قائمة التواريخ. صيغة العرض من الخاصية FormatString = dd-MM-yyyy
        public override void LoadData()
        {
            dateComboBox.Items.Clear();
            foreach (DateTime date in archive.GetDates())
                dateComboBox.Items.Add(date);

            if (archive.IsEmpty)
                infoLabel.Text = "لا توجد أسعار. استخدم زر استيراد JSON لإضافة ملفات.";
            else
                dateComboBox.SelectedIndex = dateComboBox.Items.Count - 1; // أحدث يوم
        }

        private void dateComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            DailyRates day = archive.GetDay((DateTime)dateComboBox.SelectedItem);

            List<RateRow> rows = new List<RateRow>();
            foreach (KeyValuePair<string, decimal> rate in day.Rates)
            {
                rows.Add(new RateRow
                {
                    Code = rate.Key,
                    Name = CurrencyNames.Get(rate.Key),
                    Rate = rate.Value
                });
            }
            ratesGrid.DataSource = rows;

            infoLabel.Text = "عدد العملات: " + Ltr + rows.Count +
                             "    |    تاريخ البيانات: " + Ltr + day.Date.ToString("dd-MM-yyyy");
        }

        private void importButton_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "JSON files|*.json";
                dialog.Multiselect = true;
                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                List<string> errors = archive.LoadFiles(dialog.FileNames);
                LoadData();

                string message = "تم استيراد " + (dialog.FileNames.Length - errors.Count) + " ملف";
                if (errors.Count > 0)
                    message += "\n\nملفات لم يتم استيرادها:\n" + string.Join("\n", errors);
                ShowMessage(message);
            }
        }
    }
}

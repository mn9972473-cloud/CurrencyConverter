using System;
using System.Globalization;
using System.Linq;

namespace CurrencyConverter
{
    public partial class ConvertForm : BasePage
    {
        private DailyRates latest;
        private FavoritesService favorites;
        private ConversionService service = new ConversionService();
        private string startFrom;
        private string startTo;

        public ConvertForm(RatesArchive archive, FavoritesService favorites, string from, string to)
        {
            InitializeComponent();
            latest = archive.Latest;
            this.favorites = favorites;
            startFrom = from;
            startTo = to;
        }

        public override void LoadData()
        {
            if (latest == null)
            {
                dateLabel.Text = "لا توجد أسعار. استورد ملفات JSON من شاشة أسعار العملات.";
                return;
            }

            dateLabel.Text = "أحدث تاريخ للأسعار: " + Ltr + latest.Date.ToString("yyyy-MM-dd");
            string[] codes = latest.Rates.Keys.ToArray();
            fromComboBox.Items.AddRange(codes);
            toComboBox.Items.AddRange(codes);
            fromComboBox.SelectedItem = startFrom;
            toComboBox.SelectedItem = startTo;
        }

        // ترجع نص الخطأ، أو نصاً فارغاً إذا نجح الحساب
        private string Calculate()
        {
            resultTextBox.Clear();
            rateLabel.Text = "";

            if (fromComboBox.SelectedItem == null || toComboBox.SelectedItem == null)
                return "اختر العملتين أولاً";

            string from = fromComboBox.Text;
            string to = toComboBox.Text;
            rateLabel.Text = "1 " + from + " = " + service.GetRate(latest, from, to).ToString("F6") + " " + to;

            // AllowDecimalPoint وحدها تعني: أرقام وفاصلة عشرية، بدون إشارة سالبة
            decimal amount;
            if (!decimal.TryParse(amountTextBox.Text.Trim(), NumberStyles.AllowDecimalPoint,
                                  CultureInfo.InvariantCulture, out amount))
                return "أدخل مبلغاً رقمياً غير سالب";

            resultTextBox.Text = service.Convert(latest, from, to, amount).ToString("F4") + " " + to;
            return "";
        }

        // تعمل عند تغيير المبلغ أو أي من العملتين
        private void input_Changed(object sender, EventArgs e)
        {
            Calculate();
        }

        private void convertButton_Click(object sender, EventArgs e)
        {
            string error = Calculate();
            if (error != "")
                ShowMessage(error);
        }

        private void swapButton_Click(object sender, EventArgs e)
        {
            int from = fromComboBox.SelectedIndex;
            fromComboBox.SelectedIndex = toComboBox.SelectedIndex;
            toComboBox.SelectedIndex = from;
        }

        private void addFavoriteButton_Click(object sender, EventArgs e)
        {
            if (fromComboBox.SelectedItem == null || toComboBox.SelectedItem == null)
                ShowMessage("اختر العملتين أولاً");
            else if (favorites.Add(fromComboBox.Text, toComboBox.Text))
                ShowMessage("تمت إضافة الزوج إلى المفضلة");
            else
                ShowMessage("هذا الزوج موجود في المفضلة");
        }
    }
}

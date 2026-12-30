using System;
using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverter
{
    public partial class MainForm : Form
    {
        private RatesArchive archive;
        private FavoritesService favorites = new FavoritesService();
        private BasePage currentPage;

        public bool LoggedOut { get; private set; }

        public MainForm(RatesArchive archive)
        {
            InitializeComponent();
            this.archive = archive;
            OpenPage(new HomeForm(), homeButton);
        }

        // عرض Form داخل Panel. المتغير من نوع الأم BasePage ويقبل أي شاشة ترث منها
        private void OpenPage(BasePage page, Button button)
        {
            if (currentPage != null)
                currentPage.Dispose();

            currentPage = page;
            page.TopLevel = false;
            page.Dock = DockStyle.Fill;
            contentPanel.Controls.Add(page);
            page.LoadData();
            page.Show();

            // تلوين زر الشاشة المفتوحة
            foreach (Control control in sidePanel.Controls)
                control.BackColor = sidePanel.BackColor;
            button.BackColor = Color.FromArgb(36, 107, 160);
        }

        // طي القائمة الجانبية أو توسيعها
        private void menuButton_Click(object sender, EventArgs e)
        {
            bool expand = sidePanel.Width == 60;
            if (expand)
            {
                sidePanel.Width = 190;
                menuButton.Text = "☰  القائمة";
            }
            else
            {
                sidePanel.Width = 60;
                menuButton.Text = "☰";
            }

            foreach (Control control in sidePanel.Controls)
            {
                if (control != menuButton)
                    control.Visible = expand;
            }
        }

        private void homeButton_Click(object sender, EventArgs e)
        {
            OpenPage(new HomeForm(), homeButton);
        }

        private void ratesButton_Click(object sender, EventArgs e)
        {
            OpenPage(new RatesForm(archive), ratesButton);
        }

        private void convertButton_Click(object sender, EventArgs e)
        {
            OpenConvertPage("USD", "ILS");
        }

        private void OpenConvertPage(string from, string to)
        {
            OpenPage(new ConvertForm(archive, favorites, from, to), convertButton);
        }

        private void favoritesButton_Click(object sender, EventArgs e)
        {
            FavoritesForm page = new FavoritesForm(favorites);
            // BeginInvoke: ننتظر انتهاء حدث النقر قبل إغلاق شاشة المفضلة
            page.PairSelected += pair =>
                BeginInvoke(new Action(() => OpenConvertPage(pair.Item1, pair.Item2)));
            OpenPage(page, favoritesButton);
        }

        private void historyButton_Click(object sender, EventArgs e)
        {
            OpenPage(new HistoryForm(archive), historyButton);
        }

        private void logoutButton_Click(object sender, EventArgs e)
        {
            favorites.Clear();
            LoggedOut = true;
            Close();
        }
    }
}

using System;
using System.Windows.Forms;

namespace CurrencyConverter
{
    public partial class FavoritesForm : BasePage
    {
        private FavoritesService favorites;

        // حدث تستقبله MainForm لتفتح شاشة التحويل بالزوج المختار
        public event Action<Tuple<string, string>> PairSelected;

        public FavoritesForm(FavoritesService favorites)
        {
            InitializeComponent();
            StyleGrid(favoritesGrid);
            this.favorites = favorites;
        }

        public override void LoadData()
        {
            favoritesGrid.DataSource = favorites.GetAll();
        }

        // الزوج الموجود في الصف المحدد، أو null إذا لم يحدد أي صف
        private Tuple<string, string> GetSelectedPair()
        {
            if (favoritesGrid.CurrentRow == null)
            {
                ShowMessage("اختر زوجاً من الجدول أولاً");
                return null;
            }
            return (Tuple<string, string>)favoritesGrid.CurrentRow.DataBoundItem;
        }

        private void useButton_Click(object sender, EventArgs e)
        {
            Tuple<string, string> pair = GetSelectedPair();
            if (pair != null && PairSelected != null)
                PairSelected(pair);
        }

        private void deleteButton_Click(object sender, EventArgs e)
        {
            Tuple<string, string> pair = GetSelectedPair();
            if (pair != null)
            {
                favorites.Remove(pair);
                LoadData();
            }
        }

        private void favoritesGrid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) // النقر على رأس العمود
                return;

            useButton_Click(sender, e);
        }
    }
}

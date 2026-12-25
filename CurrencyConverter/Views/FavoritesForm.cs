using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CurrencyConverter.Services;

namespace CurrencyConverter.Views
{
    public partial class FavoritesForm : PageForm
    {
        private SessionService Session;
        private MainForm MainScreen;

        public FavoritesForm(SessionService session, MainForm mainScreen)
        {
            InitializeComponent();
            Session = session;
            MainScreen = mainScreen;

            FavoritesGrid.AutoGenerateColumns = false;
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            FavoritesGrid.DataSource = null;
            FavoritesGrid.DataSource = Session.GetFavorites();
        }
        public override string GetTitle()
        {
            return "المفضلة";
        }

        private void DeleteBtn_Click(object sender, EventArgs e)
        {
            if (FavoritesGrid.SelectedRows.Count == 1)
            {
                Tuple<string, string> pair = FavoritesGrid.SelectedRows[0].DataBoundItem as Tuple<string, string>;

                Session.RemoveFavorite(pair.Item1, pair.Item2);

                RefreshGrid();
            }
            else
            {
                MessageBox.Show("الرجاء اختيار زوج من الجدول", "حذف", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void UsePairBtn_Click(object sender, EventArgs e)
        {
            if (FavoritesGrid.SelectedRows.Count == 1)
            {
                Tuple<string, string> pair = FavoritesGrid.SelectedRows[0].DataBoundItem as Tuple<string, string>;
                MainScreen.OpenConverter(pair.Item1, pair.Item2);
            }
            else
            {
                MessageBox.Show("الرجاء اختيار زوج من الجدول", "استخدام الزوج", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void FavoritesGrid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            UsePairBtn_Click(sender, e);
        }
    }

}



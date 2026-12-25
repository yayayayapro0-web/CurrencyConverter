using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using CurrencyConverter.Services;

namespace CurrencyConverter.Views
{
    public partial class MainForm : Form
    {
        public bool LoggedOut { get; private set; }
        private IRateRepository Repository = new JsonRateRepository();
        private SessionService Session = new SessionService();

        public MainForm()
        {
            InitializeComponent();
            string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
            string errors = Repository.LoadFolder(folder);
            if (!string.IsNullOrEmpty(errors))
                MessageBox.Show(errors, "تحميل ملفات الأسعار", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            ShowPage(new HomeForm());
        }

        private void ShowPage(PageForm page)
        {
            ContentPanel.Controls.Clear();
            page.TopLevel = false;
            page.FormBorderStyle = FormBorderStyle.None;
            page.Dock = DockStyle.Fill;
            ContentPanel.Controls.Add(page);
            page.Show();
            Text = "Currency Converter Application | " + page.GetTitle();
        }
        public void OpenConverter(string fromCode, string toCode)
        {
            ShowPage(new ConverterForm(Repository, Session, fromCode, toCode));
        }

        private void ToggleBtn_Click(object sender, EventArgs e)
        {
            if (MenuPanel.Width == 220)
            {
                MenuPanel.Width = 60;
                ToggleBtn.Text = "☰";
                HomeBtn.Text = "⌂";
                RatesBtn.Text = "≡";
                ConvertBtn.Text = "⇄";
                FavoritesBtn.Text = "★";
                TrendBtn.Text = "↗";
                LogoutBtn.Text = "↪";
            }
            else
            {
                MenuPanel.Width = 220;
                ToggleBtn.Text = "☰  القائمة";
                HomeBtn.Text = "⌂  الرئيسية";
                RatesBtn.Text = "≡  أسعار العملات";
                ConvertBtn.Text = "⇄  تحويل العملات";
                FavoritesBtn.Text = "★  المفضلة";
                TrendBtn.Text = "↗  التحليل التاريخي";
                LogoutBtn.Text = "↪  تسجيل الخروج";
            }
        }

        private void LogoutBtn_Click(object sender, EventArgs e)
        {
            Session.Clear();
            LoggedOut = true;
            Close();
        }

        private void FavoritesBtn_Click(object sender, EventArgs e)
        {
            ShowPage(new FavoritesForm(Session, this));
        }

        private void ConvertBtn_Click(object sender, EventArgs e)
        {
            ShowPage(new ConverterForm(Repository, Session, "USD", "ILS"));
        }

        private void RatesBtn_Click(object sender, EventArgs e)
        {
            ShowPage(new RatesForm(Repository));
        }

        private void HomeBtn_Click(object sender, EventArgs e)
        {
            ShowPage(new HomeForm());
        }

        private void TrendBtn_Click(object sender, EventArgs e)
        {
            ShowPage(new TrendForm(Repository));
        }

        private void ContentPanel_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
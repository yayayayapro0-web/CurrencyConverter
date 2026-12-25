using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CurrencyConverter.Models;
using CurrencyConverter.Services;

namespace CurrencyConverter.Views
{
    public partial class ConverterForm : PageForm
    {
        private IRateRepository Repository;
        private SessionService Session;
        private CurrencyService Service = new CurrencyService();
        private ExchangeRateDay LatestDay;

        public ConverterForm(IRateRepository repository, SessionService session, string fromCode, string toCode)
        {
            InitializeComponent();
            Repository = repository;
            Session = session;
            LatestDay = Repository.GetLatestDay();

            if (LatestDay == null)
            {
                LatestDateLbl.Text = "لا توجد أسعار متاحة، استورد ملفات JSON من شاشة الأسعار";
                ConvertBtn.Enabled = false;
                SwapBtn.Enabled = false;
                FavoriteBtn.Enabled = false;
                return;
            }

            LatestDateLbl.Text = "أحدث تاريخ للأسعار: " + "\u202A" + LatestDay.Date + "\u202C";

            foreach (string code in LatestDay.Rates.Keys)
            {
                FromCmb.Items.Add(code);
                ToCmb.Items.Add(code);
            }

            FromCmb.SelectedItem = fromCode;
            ToCmb.SelectedItem = toCode;

            if (FromCmb.SelectedIndex == -1)
                FromCmb.SelectedIndex = 0;
            if (ToCmb.SelectedIndex == -1)
                ToCmb.SelectedIndex = 0;

            ShowResult();
        }
        public override string GetTitle()
        {
            return "تحويل العملات";
        }

        private void ShowResult()
        {
            if (LatestDay == null || FromCmb.SelectedItem == null || ToCmb.SelectedItem == null)
                return;

            string fromCode = FromCmb.SelectedItem.ToString();
            string toCode = ToCmb.SelectedItem.ToString();

            try
            {
                decimal result = Service.Convert(LatestDay, fromCode, toCode, AmountNum.Value);
                decimal unitRate = Service.GetUnitRate(LatestDay, fromCode, toCode);

                ResultTxt.Text = "\u202A" + result.ToString("0.0000") + " " + toCode + "\u202C";
                UnitRateLbl.Text = "\u202A" + "1 " + fromCode + " = " + unitRate.ToString("0.000000") + " " + toCode + "\u202C";
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "خطأ في التحويل", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void FromLbl_Click(object sender, EventArgs e)
        {

        }

        private void ToLbl_Click(object sender, EventArgs e)
        {

        }

        private void AmountLbl_Click(object sender, EventArgs e)
        {

        }

        private void SwapBtn_Click(object sender, EventArgs e)
        {
            string fromCode = FromCmb.SelectedItem.ToString();
            FromCmb.SelectedItem = ToCmb.SelectedItem;
            ToCmb.SelectedItem = fromCode;
            ShowResult();
        }

        private void ConvertBtn_Click(object sender, EventArgs e)
        {
            ShowResult();
        }

        private void AmountNum_ValueChanged(object sender, EventArgs e)
        {
            ShowResult();
        }

        private void AmountNum_KeyUp(object sender, KeyEventArgs e)
        {
            ShowResult();
        }

        private void FromCmb_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowResult();
        }

        private void ToCmb_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowResult();
        }

        private void FavoriteBtn_Click(object sender, EventArgs e)
        {
            string message = Session.AddFavorite(FromCmb.SelectedItem.ToString(), ToCmb.SelectedItem.ToString());
            MessageBox.Show(message);
        }
    }
}
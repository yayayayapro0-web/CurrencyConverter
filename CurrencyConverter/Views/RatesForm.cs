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
    public partial class RatesForm : PageForm
    {
        private IRateRepository Repository;

        public RatesForm(IRateRepository repository)
        {
            InitializeComponent();
            Repository = repository;

            RatesGrid.AutoGenerateColumns = false;
            DateCmb.FormattingEnabled = true;
            DateCmb.FormatString = "yyyy-MM-dd";

            LoadDates();
        }
        public override string GetTitle()
        {
            return "أسعار العملات";
        }

        private void LoadDates()
        {
            DateCmb.Items.Clear();

            List<DateTime> dates = Repository.GetDates();
            foreach (DateTime date in dates)
                DateCmb.Items.Add(date);

            if (DateCmb.Items.Count > 0)
            {
                DateCmb.SelectedIndex = DateCmb.Items.Count - 1;
            }
            else
            {
                RatesGrid.DataSource = null;
                InfoLbl.Text = "لا توجد أسعار متاحة، استخدم زر استيراد JSON";
            }
        }

        private void DateCmb_SelectedIndexChanged(object sender, EventArgs e)
        {
            DateTime date = (DateTime)DateCmb.SelectedItem;
            List<CurrencyRate> rates = Repository.GetRates(date);

            RatesGrid.DataSource = null;
            RatesGrid.DataSource = rates;

            if (rates.Count == 0)
            {
                InfoLbl.Text = "لا توجد أسعار لهذا التاريخ";
                return;
            }

            InfoLbl.Text = "عدد العملات: " + rates.Count + "   |   تاريخ البيانات: " + date.ToString("yyyy-MM-dd");
        }
        private void DateLbl_Click(object sender, EventArgs e)
        {

        }

        private void ImportBtn_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "JSON files (*.json)|*.json";
            dialog.Multiselect = true;
            dialog.Title = "اختر ملفات الأسعار";

            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            string errors = string.Empty;
            int loaded = 0;

            foreach (string file in dialog.FileNames)
            {
                string message = Repository.LoadFile(file);
                if (string.IsNullOrEmpty(message))
                    loaded++;
                else
                    errors += message + Environment.NewLine;
            }

            LoadDates();

            if (!string.IsNullOrEmpty(errors))
                MessageBox.Show("تم استيراد " + loaded + " ملف" + Environment.NewLine + errors, "استيراد JSON", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            else
                MessageBox.Show("تم استيراد " + loaded + " ملف بنجاح", "استيراد JSON", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
    }



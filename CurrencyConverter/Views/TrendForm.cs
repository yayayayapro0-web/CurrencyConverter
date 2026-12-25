using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using CurrencyConverter.Models;
using CurrencyConverter.Services;

namespace CurrencyConverter.Views
{
    public partial class TrendForm : PageForm
    {
        private IRateRepository Repository;

        public TrendForm(IRateRepository repository)
        {
            InitializeComponent();
            Repository = repository;

            List<DateTime> dates = Repository.GetDates();
            if (dates.Count == 0)
            {
                SummaryLbl.Text = "لا توجد أسعار متاحة، استورد ملفات JSON من شاشة الأسعار";
                DrawBtn.Enabled = false;
                return;
            }

            StartDtp.Value = dates[0];
            EndDtp.Value = dates[dates.Count - 1];

            foreach (string code in Repository.GetLatestDay().Rates.Keys)
            {
                if (code != "USD")
                    CurrencyCmb.Items.Add(code);
            }

            CurrencyCmb.SelectedItem = "ILS";
            if (CurrencyCmb.SelectedIndex == -1 && CurrencyCmb.Items.Count > 0)
                CurrencyCmb.SelectedIndex = 0;
        }

        public override string GetTitle()
        {
            return "التحليل التاريخي";
        }

        private void DrawBtn_Click(object sender, EventArgs e)
        {
            if (CurrencyCmb.SelectedItem == null)
            {
                MessageBox.Show("الرجاء اختيار العملة", "التحليل التاريخي", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (StartDtp.Value.Date > EndDtp.Value.Date)
            {
                MessageBox.Show("تاريخ البداية يجب أن يكون قبل تاريخ النهاية", "التحليل التاريخي", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string code = CurrencyCmb.SelectedItem.ToString();
            List<TrendPoint> points = Repository.GetTrend(code, StartDtp.Value, EndDtp.Value);

            TrendChart.Series.Clear();
            TrendChart.Legends.Clear();

            if (points.Count == 0)
            {
                SummaryLbl.Text = "لا توجد بيانات في هذه الفترة";
                MessageBox.Show("لا توجد أسعار للعملة " + code + " في الفترة المختارة", "التحليل التاريخي", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Series series = new Series(code);
            series.ChartType = SeriesChartType.Line;
            series.BorderWidth = 3;
            series.MarkerStyle = MarkerStyle.Circle;
            series.MarkerSize = 8;
            series.XValueType = ChartValueType.Date;

            decimal min = points[0].Rate;
            decimal max = points[0].Rate;
            decimal total = 0;

            foreach (TrendPoint point in points)
            {
                series.Points.AddXY(point.Date, point.Rate);

                if (point.Rate < min)
                    min = point.Rate;
                if (point.Rate > max)
                    max = point.Rate;

                total += point.Rate;
            }

            decimal average = total / points.Count;

            TrendChart.Series.Add(series);

            ChartArea area = TrendChart.ChartAreas[0];
            area.AxisX.LabelStyle.Format = "dd-MM";
            area.AxisX.IntervalType = DateTimeIntervalType.Days;
            area.AxisX.Interval = 1;
            area.AxisY.IsStartedFromZero = false;
            area.AxisY.LabelStyle.Format = "0.0000";

            SummaryLbl.Text = "عدد الأيام: " + points.Count
                + "   |   أدنى: " + min.ToString("0.0000")
                + "   |   أعلى: " + max.ToString("0.0000")
                + "   |   المتوسط: " + average.ToString("0.0000");
        }
    }
}
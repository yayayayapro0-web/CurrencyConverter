namespace CurrencyConverter.Views
{
    partial class TrendForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.TitleLbl = new System.Windows.Forms.Label();
            this.StartLbl = new System.Windows.Forms.Label();
            this.EndLbl = new System.Windows.Forms.Label();
            this.CurrencyLbl = new System.Windows.Forms.Label();
            this.SummaryLbl = new System.Windows.Forms.Label();
            this.StartDtp = new System.Windows.Forms.DateTimePicker();
            this.EndDtp = new System.Windows.Forms.DateTimePicker();
            this.CurrencyCmb = new System.Windows.Forms.ComboBox();
            this.DrawBtn = new System.Windows.Forms.Button();
            this.TrendChart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            ((System.ComponentModel.ISupportInitialize)(this.TrendChart)).BeginInit();
            this.SuspendLayout();
            // 
            // TitleLbl
            // 
            this.TitleLbl.AutoSize = true;
            this.TitleLbl.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TitleLbl.Location = new System.Drawing.Point(30, 22);
            this.TitleLbl.Name = "TitleLbl";
            this.TitleLbl.Size = new System.Drawing.Size(350, 38);
            this.TitleLbl.TabIndex = 0;
            this.TitleLbl.Text = "التحليل التاريخي مقابل الدولار";
            // 
            // StartLbl
            // 
            this.StartLbl.AutoSize = true;
            this.StartLbl.Location = new System.Drawing.Point(30, 94);
            this.StartLbl.Name = "StartLbl";
            this.StartLbl.Size = new System.Drawing.Size(70, 23);
            this.StartLbl.TabIndex = 1;
            this.StartLbl.Text = "من تاريخ";
            // 
            // EndLbl
            // 
            this.EndLbl.AutoSize = true;
            this.EndLbl.Location = new System.Drawing.Point(30, 144);
            this.EndLbl.Name = "EndLbl";
            this.EndLbl.Size = new System.Drawing.Size(73, 23);
            this.EndLbl.TabIndex = 2;
            this.EndLbl.Text = "إلى تاريخ";
            // 
            // CurrencyLbl
            // 
            this.CurrencyLbl.AutoSize = true;
            this.CurrencyLbl.Location = new System.Drawing.Point(380, 94);
            this.CurrencyLbl.Name = "CurrencyLbl";
            this.CurrencyLbl.Size = new System.Drawing.Size(55, 23);
            this.CurrencyLbl.TabIndex = 3;
            this.CurrencyLbl.Text = "العملة";
            // 
            // SummaryLbl
            // 
            this.SummaryLbl.AutoSize = true;
            this.SummaryLbl.Location = new System.Drawing.Point(30, 455);
            this.SummaryLbl.Name = "SummaryLbl";
            this.SummaryLbl.Size = new System.Drawing.Size(17, 23);
            this.SummaryLbl.TabIndex = 4;
            this.SummaryLbl.Text = "-";
            // 
            // StartDtp
            // 
            this.StartDtp.CustomFormat = "yyyy-MM-dd";
            this.StartDtp.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.StartDtp.Location = new System.Drawing.Point(115, 90);
            this.StartDtp.Name = "StartDtp";
            this.StartDtp.Size = new System.Drawing.Size(150, 30);
            this.StartDtp.TabIndex = 5;
            // 
            // EndDtp
            // 
            this.EndDtp.CustomFormat = "yyyy-MM-dd";
            this.EndDtp.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.EndDtp.Location = new System.Drawing.Point(115, 140);
            this.EndDtp.Name = "EndDtp";
            this.EndDtp.Size = new System.Drawing.Size(150, 30);
            this.EndDtp.TabIndex = 6;
            // 
            // CurrencyCmb
            // 
            this.CurrencyCmb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CurrencyCmb.FormattingEnabled = true;
            this.CurrencyCmb.Location = new System.Drawing.Point(450, 90);
            this.CurrencyCmb.Name = "CurrencyCmb";
            this.CurrencyCmb.Size = new System.Drawing.Size(150, 31);
            this.CurrencyCmb.TabIndex = 7;
            // 
            // DrawBtn
            // 
            this.DrawBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(78)))), ((int)(((byte)(121)))));
            this.DrawBtn.FlatAppearance.BorderSize = 0;
            this.DrawBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.DrawBtn.ForeColor = System.Drawing.Color.White;
            this.DrawBtn.Location = new System.Drawing.Point(450, 138);
            this.DrawBtn.Name = "DrawBtn";
            this.DrawBtn.Size = new System.Drawing.Size(150, 32);
            this.DrawBtn.TabIndex = 8;
            this.DrawBtn.Text = "عرض الرسم";
            this.DrawBtn.UseVisualStyleBackColor = false;
            this.DrawBtn.Click += new System.EventHandler(this.DrawBtn_Click);
            // 
            // TrendChart
            // 
            chartArea1.Name = "ChartArea1";
            this.TrendChart.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.TrendChart.Legends.Add(legend1);
            this.TrendChart.Location = new System.Drawing.Point(30, 190);
            this.TrendChart.Name = "TrendChart";
            this.TrendChart.RightToLeft = System.Windows.Forms.RightToLeft.No;
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.TrendChart.Series.Add(series1);
            this.TrendChart.Size = new System.Drawing.Size(680, 250);
            this.TrendChart.TabIndex = 9;
            this.TrendChart.Text = "chart1";
            // 
            // TrendForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(742, 503);
            this.Controls.Add(this.TrendChart);
            this.Controls.Add(this.DrawBtn);
            this.Controls.Add(this.CurrencyCmb);
            this.Controls.Add(this.EndDtp);
            this.Controls.Add(this.StartDtp);
            this.Controls.Add(this.SummaryLbl);
            this.Controls.Add(this.CurrencyLbl);
            this.Controls.Add(this.EndLbl);
            this.Controls.Add(this.StartLbl);
            this.Controls.Add(this.TitleLbl);
            this.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "TrendForm";
            this.Text = "TrendForm";
            ((System.ComponentModel.ISupportInitialize)(this.TrendChart)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label TitleLbl;
        private System.Windows.Forms.Label StartLbl;
        private System.Windows.Forms.Label EndLbl;
        private System.Windows.Forms.Label CurrencyLbl;
        private System.Windows.Forms.Label SummaryLbl;
        private System.Windows.Forms.DateTimePicker StartDtp;
        private System.Windows.Forms.DateTimePicker EndDtp;
        private System.Windows.Forms.ComboBox CurrencyCmb;
        private System.Windows.Forms.Button DrawBtn;
        private System.Windows.Forms.DataVisualization.Charting.Chart TrendChart;
    }
}
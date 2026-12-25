namespace CurrencyConverter.Views
{
    partial class ConverterForm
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
            this.TitleLbl = new System.Windows.Forms.Label();
            this.LatestDateLbl = new System.Windows.Forms.Label();
            this.FromLbl = new System.Windows.Forms.Label();
            this.AmountLbl = new System.Windows.Forms.Label();
            this.ToLbl = new System.Windows.Forms.Label();
            this.ResultLbl = new System.Windows.Forms.Label();
            this.UnitRateLbl = new System.Windows.Forms.Label();
            this.FromCmb = new System.Windows.Forms.ComboBox();
            this.SwapBtn = new System.Windows.Forms.Button();
            this.ToCmb = new System.Windows.Forms.ComboBox();
            this.ResultTxt = new System.Windows.Forms.TextBox();
            this.FavoriteBtn = new System.Windows.Forms.Button();
            this.ConvertBtn = new System.Windows.Forms.Button();
            this.AmountNum = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.AmountNum)).BeginInit();
            this.SuspendLayout();
            // 
            // TitleLbl
            // 
            this.TitleLbl.AutoSize = true;
            this.TitleLbl.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TitleLbl.Location = new System.Drawing.Point(108, 20);
            this.TitleLbl.Name = "TitleLbl";
            this.TitleLbl.Size = new System.Drawing.Size(184, 38);
            this.TitleLbl.TabIndex = 0;
            this.TitleLbl.Text = "تحويل العملات";
            // 
            // LatestDateLbl
            // 
            this.LatestDateLbl.AutoSize = true;
            this.LatestDateLbl.Location = new System.Drawing.Point(132, 67);
            this.LatestDateLbl.Name = "LatestDateLbl";
            this.LatestDateLbl.Size = new System.Drawing.Size(160, 23);
            this.LatestDateLbl.TabIndex = 1;
            this.LatestDateLbl.Text = "أحدث تاريخ للأسعار: -";
            // 
            // FromLbl
            // 
            this.FromLbl.AutoSize = true;
            this.FromLbl.Location = new System.Drawing.Point(221, 105);
            this.FromLbl.Name = "FromLbl";
            this.FromLbl.Size = new System.Drawing.Size(71, 23);
            this.FromLbl.TabIndex = 2;
            this.FromLbl.Text = "من عملة";
            this.FromLbl.Click += new System.EventHandler(this.FromLbl_Click);
            // 
            // AmountLbl
            // 
            this.AmountLbl.AutoSize = true;
            this.AmountLbl.Location = new System.Drawing.Point(231, 144);
            this.AmountLbl.Name = "AmountLbl";
            this.AmountLbl.Size = new System.Drawing.Size(52, 23);
            this.AmountLbl.TabIndex = 3;
            this.AmountLbl.Text = "المبلغ";
            this.AmountLbl.Click += new System.EventHandler(this.AmountLbl_Click);
            // 
            // ToLbl
            // 
            this.ToLbl.AutoSize = true;
            this.ToLbl.Location = new System.Drawing.Point(209, 254);
            this.ToLbl.Name = "ToLbl";
            this.ToLbl.Size = new System.Drawing.Size(74, 23);
            this.ToLbl.TabIndex = 4;
            this.ToLbl.Text = "إلى عملة";
            this.ToLbl.Click += new System.EventHandler(this.ToLbl_Click);
            // 
            // ResultLbl
            // 
            this.ResultLbl.AutoSize = true;
            this.ResultLbl.Location = new System.Drawing.Point(152, 309);
            this.ResultLbl.Name = "ResultLbl";
            this.ResultLbl.Size = new System.Drawing.Size(140, 23);
            this.ResultLbl.TabIndex = 5;
            this.ResultLbl.Text = "المبلغ بعد التحويل";
            // 
            // UnitRateLbl
            // 
            this.UnitRateLbl.AutoSize = true;
            this.UnitRateLbl.Location = new System.Drawing.Point(411, 453);
            this.UnitRateLbl.Name = "UnitRateLbl";
            this.UnitRateLbl.Size = new System.Drawing.Size(15, 23);
            this.UnitRateLbl.TabIndex = 6;
            this.UnitRateLbl.Text = " ";
            // 
            // FromCmb
            // 
            this.FromCmb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.FromCmb.FormattingEnabled = true;
            this.FromCmb.Location = new System.Drawing.Point(314, 102);
            this.FromCmb.Name = "FromCmb";
            this.FromCmb.Size = new System.Drawing.Size(250, 31);
            this.FromCmb.TabIndex = 7;
            this.FromCmb.SelectedIndexChanged += new System.EventHandler(this.FromCmb_SelectedIndexChanged);
            // 
            // SwapBtn
            // 
            this.SwapBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(78)))), ((int)(((byte)(121)))));
            this.SwapBtn.FlatAppearance.BorderSize = 0;
            this.SwapBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.SwapBtn.ForeColor = System.Drawing.Color.White;
            this.SwapBtn.Location = new System.Drawing.Point(341, 198);
            this.SwapBtn.Name = "SwapBtn";
            this.SwapBtn.Size = new System.Drawing.Size(223, 39);
            this.SwapBtn.TabIndex = 8;
            this.SwapBtn.Text = "⇅ تبديل العملات";
            this.SwapBtn.UseVisualStyleBackColor = false;
            this.SwapBtn.Click += new System.EventHandler(this.SwapBtn_Click);
            // 
            // ToCmb
            // 
            this.ToCmb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ToCmb.FormattingEnabled = true;
            this.ToCmb.Location = new System.Drawing.Point(324, 254);
            this.ToCmb.Name = "ToCmb";
            this.ToCmb.Size = new System.Drawing.Size(250, 31);
            this.ToCmb.TabIndex = 9;
            this.ToCmb.SelectedIndexChanged += new System.EventHandler(this.ToCmb_SelectedIndexChanged);
            // 
            // ResultTxt
            // 
            this.ResultTxt.BackColor = System.Drawing.Color.White;
            this.ResultTxt.Location = new System.Drawing.Point(324, 309);
            this.ResultTxt.Name = "ResultTxt";
            this.ResultTxt.ReadOnly = true;
            this.ResultTxt.Size = new System.Drawing.Size(250, 30);
            this.ResultTxt.TabIndex = 10;
            // 
            // FavoriteBtn
            // 
            this.FavoriteBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(78)))), ((int)(((byte)(121)))));
            this.FavoriteBtn.FlatAppearance.BorderSize = 0;
            this.FavoriteBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.FavoriteBtn.ForeColor = System.Drawing.Color.White;
            this.FavoriteBtn.Location = new System.Drawing.Point(267, 407);
            this.FavoriteBtn.Name = "FavoriteBtn";
            this.FavoriteBtn.Size = new System.Drawing.Size(160, 32);
            this.FavoriteBtn.TabIndex = 11;
            this.FavoriteBtn.Text = "★ إضافة للمفضلة";
            this.FavoriteBtn.UseVisualStyleBackColor = false;
            this.FavoriteBtn.Click += new System.EventHandler(this.FavoriteBtn_Click);
            // 
            // ConvertBtn
            // 
            this.ConvertBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(78)))), ((int)(((byte)(121)))));
            this.ConvertBtn.FlatAppearance.BorderSize = 0;
            this.ConvertBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ConvertBtn.ForeColor = System.Drawing.Color.White;
            this.ConvertBtn.Location = new System.Drawing.Point(473, 407);
            this.ConvertBtn.Name = "ConvertBtn";
            this.ConvertBtn.Size = new System.Drawing.Size(120, 32);
            this.ConvertBtn.TabIndex = 12;
            this.ConvertBtn.Text = "تحويل";
            this.ConvertBtn.UseVisualStyleBackColor = false;
            this.ConvertBtn.Click += new System.EventHandler(this.ConvertBtn_Click);
            // 
            // AmountNum
            // 
            this.AmountNum.DecimalPlaces = 2;
            this.AmountNum.Location = new System.Drawing.Point(314, 145);
            this.AmountNum.Maximum = new decimal(new int[] {
            1000000000,
            0,
            0,
            0});
            this.AmountNum.Name = "AmountNum";
            this.AmountNum.Size = new System.Drawing.Size(250, 30);
            this.AmountNum.TabIndex = 13;
            this.AmountNum.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.AmountNum.ValueChanged += new System.EventHandler(this.AmountNum_ValueChanged);
            this.AmountNum.KeyUp += new System.Windows.Forms.KeyEventHandler(this.AmountNum_KeyUp);
            // 
            // ConverterForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(742, 503);
            this.Controls.Add(this.AmountNum);
            this.Controls.Add(this.ConvertBtn);
            this.Controls.Add(this.FavoriteBtn);
            this.Controls.Add(this.ResultTxt);
            this.Controls.Add(this.ToCmb);
            this.Controls.Add(this.SwapBtn);
            this.Controls.Add(this.FromCmb);
            this.Controls.Add(this.UnitRateLbl);
            this.Controls.Add(this.ResultLbl);
            this.Controls.Add(this.ToLbl);
            this.Controls.Add(this.AmountLbl);
            this.Controls.Add(this.FromLbl);
            this.Controls.Add(this.LatestDateLbl);
            this.Controls.Add(this.TitleLbl);
            this.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "ConverterForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.Text = "ConverterForm";
            ((System.ComponentModel.ISupportInitialize)(this.AmountNum)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label TitleLbl;
        private System.Windows.Forms.Label LatestDateLbl;
        private System.Windows.Forms.Label FromLbl;
        private System.Windows.Forms.Label AmountLbl;
        private System.Windows.Forms.Label ToLbl;
        private System.Windows.Forms.Label ResultLbl;
        private System.Windows.Forms.Label UnitRateLbl;
        private System.Windows.Forms.ComboBox FromCmb;
        private System.Windows.Forms.Button SwapBtn;
        private System.Windows.Forms.ComboBox ToCmb;
        private System.Windows.Forms.TextBox ResultTxt;
        private System.Windows.Forms.Button FavoriteBtn;
        private System.Windows.Forms.Button ConvertBtn;
        private System.Windows.Forms.NumericUpDown AmountNum;
    }
}
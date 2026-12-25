namespace CurrencyConverter.Views
{
    partial class MainForm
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
            this.MenuPanel = new System.Windows.Forms.Panel();
            this.TrendBtn = new System.Windows.Forms.Button();
            this.LogoutBtn = new System.Windows.Forms.Button();
            this.FavoritesBtn = new System.Windows.Forms.Button();
            this.ConvertBtn = new System.Windows.Forms.Button();
            this.RatesBtn = new System.Windows.Forms.Button();
            this.HomeBtn = new System.Windows.Forms.Button();
            this.ToggleBtn = new System.Windows.Forms.Button();
            this.ContentPanel = new System.Windows.Forms.Panel();
            this.MenuPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // MenuPanel
            // 
            this.MenuPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(95)))));
            this.MenuPanel.Controls.Add(this.TrendBtn);
            this.MenuPanel.Controls.Add(this.LogoutBtn);
            this.MenuPanel.Controls.Add(this.FavoritesBtn);
            this.MenuPanel.Controls.Add(this.ConvertBtn);
            this.MenuPanel.Controls.Add(this.RatesBtn);
            this.MenuPanel.Controls.Add(this.HomeBtn);
            this.MenuPanel.Controls.Add(this.ToggleBtn);
            this.MenuPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.MenuPanel.Location = new System.Drawing.Point(0, 0);
            this.MenuPanel.Name = "MenuPanel";
            this.MenuPanel.Size = new System.Drawing.Size(220, 553);
            this.MenuPanel.TabIndex = 0;
            // 
            // TrendBtn
            // 
            this.TrendBtn.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.TrendBtn.FlatAppearance.BorderSize = 0;
            this.TrendBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.TrendBtn.ForeColor = System.Drawing.Color.White;
            this.TrendBtn.Location = new System.Drawing.Point(3, 391);
            this.TrendBtn.Name = "TrendBtn";
            this.TrendBtn.Size = new System.Drawing.Size(220, 79);
            this.TrendBtn.TabIndex = 6;
            this.TrendBtn.Text = "↗  التحليل التاريخي";
            this.TrendBtn.UseVisualStyleBackColor = true;
            this.TrendBtn.Click += new System.EventHandler(this.TrendBtn_Click);
            // 
            // LogoutBtn
            // 
            this.LogoutBtn.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.LogoutBtn.FlatAppearance.BorderSize = 0;
            this.LogoutBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.LogoutBtn.ForeColor = System.Drawing.Color.White;
            this.LogoutBtn.Location = new System.Drawing.Point(3, 464);
            this.LogoutBtn.Name = "LogoutBtn";
            this.LogoutBtn.Size = new System.Drawing.Size(220, 77);
            this.LogoutBtn.TabIndex = 5;
            this.LogoutBtn.Text = "↪  تسجيل الخروج";
            this.LogoutBtn.UseVisualStyleBackColor = true;
            this.LogoutBtn.Click += new System.EventHandler(this.LogoutBtn_Click);
            // 
            // FavoritesBtn
            // 
            this.FavoritesBtn.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.FavoritesBtn.FlatAppearance.BorderSize = 0;
            this.FavoritesBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.FavoritesBtn.ForeColor = System.Drawing.Color.White;
            this.FavoritesBtn.Location = new System.Drawing.Point(3, 308);
            this.FavoritesBtn.Name = "FavoritesBtn";
            this.FavoritesBtn.Size = new System.Drawing.Size(220, 77);
            this.FavoritesBtn.TabIndex = 4;
            this.FavoritesBtn.Text = "★  المفضلة";
            this.FavoritesBtn.UseVisualStyleBackColor = true;
            this.FavoritesBtn.Click += new System.EventHandler(this.FavoritesBtn_Click);
            // 
            // ConvertBtn
            // 
            this.ConvertBtn.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ConvertBtn.FlatAppearance.BorderSize = 0;
            this.ConvertBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ConvertBtn.ForeColor = System.Drawing.Color.White;
            this.ConvertBtn.Location = new System.Drawing.Point(3, 231);
            this.ConvertBtn.Name = "ConvertBtn";
            this.ConvertBtn.Size = new System.Drawing.Size(220, 77);
            this.ConvertBtn.TabIndex = 3;
            this.ConvertBtn.Text = "⇄  تحويل العملات";
            this.ConvertBtn.UseVisualStyleBackColor = true;
            this.ConvertBtn.Click += new System.EventHandler(this.ConvertBtn_Click);
            // 
            // RatesBtn
            // 
            this.RatesBtn.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.RatesBtn.FlatAppearance.BorderSize = 0;
            this.RatesBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.RatesBtn.ForeColor = System.Drawing.Color.White;
            this.RatesBtn.Location = new System.Drawing.Point(3, 154);
            this.RatesBtn.Name = "RatesBtn";
            this.RatesBtn.Size = new System.Drawing.Size(220, 77);
            this.RatesBtn.TabIndex = 2;
            this.RatesBtn.Text = "≡  أسعار العملات";
            this.RatesBtn.UseVisualStyleBackColor = true;
            this.RatesBtn.Click += new System.EventHandler(this.RatesBtn_Click);
            // 
            // HomeBtn
            // 
            this.HomeBtn.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.HomeBtn.FlatAppearance.BorderSize = 0;
            this.HomeBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.HomeBtn.ForeColor = System.Drawing.Color.White;
            this.HomeBtn.Location = new System.Drawing.Point(3, 77);
            this.HomeBtn.Name = "HomeBtn";
            this.HomeBtn.Size = new System.Drawing.Size(220, 77);
            this.HomeBtn.TabIndex = 1;
            this.HomeBtn.Text = "⌂  الرئيسية";
            this.HomeBtn.UseVisualStyleBackColor = true;
            this.HomeBtn.Click += new System.EventHandler(this.HomeBtn_Click);
            // 
            // ToggleBtn
            // 
            this.ToggleBtn.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ToggleBtn.FlatAppearance.BorderSize = 0;
            this.ToggleBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ToggleBtn.ForeColor = System.Drawing.Color.White;
            this.ToggleBtn.Location = new System.Drawing.Point(3, 0);
            this.ToggleBtn.Name = "ToggleBtn";
            this.ToggleBtn.Size = new System.Drawing.Size(220, 77);
            this.ToggleBtn.TabIndex = 0;
            this.ToggleBtn.Text = "☰  القائمة";
            this.ToggleBtn.UseVisualStyleBackColor = true;
            this.ToggleBtn.Click += new System.EventHandler(this.ToggleBtn_Click);
            // 
            // ContentPanel
            // 
            this.ContentPanel.BackColor = System.Drawing.Color.White;
            this.ContentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ContentPanel.Location = new System.Drawing.Point(220, 0);
            this.ContentPanel.Name = "ContentPanel";
            this.ContentPanel.Size = new System.Drawing.Size(762, 553);
            this.ContentPanel.TabIndex = 1;
            this.ContentPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.ContentPanel_Paint);
            // 
            // MainForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(982, 553);
            this.Controls.Add(this.ContentPanel);
            this.Controls.Add(this.MenuPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "MainForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Currency Converter Application";
            this.MenuPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel MenuPanel;
        private System.Windows.Forms.Panel ContentPanel;
        private System.Windows.Forms.Button TrendBtn;
        private System.Windows.Forms.Button LogoutBtn;
        private System.Windows.Forms.Button FavoritesBtn;
        private System.Windows.Forms.Button ConvertBtn;
        private System.Windows.Forms.Button RatesBtn;
        private System.Windows.Forms.Button HomeBtn;
        private System.Windows.Forms.Button ToggleBtn;
    }
}
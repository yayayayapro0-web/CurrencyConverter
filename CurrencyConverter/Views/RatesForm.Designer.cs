namespace CurrencyConverter.Views
{
    partial class RatesForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            this.TitleLbl = new System.Windows.Forms.Label();
            this.DateLbl = new System.Windows.Forms.Label();
            this.InfoLbl = new System.Windows.Forms.Label();
            this.DateCmb = new System.Windows.Forms.ComboBox();
            this.ImportBtn = new System.Windows.Forms.Button();
            this.RatesGrid = new System.Windows.Forms.DataGridView();
            this.CodeCol = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NameCol = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RateCol = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.RatesGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // TitleLbl
            // 
            this.TitleLbl.AutoSize = true;
            this.TitleLbl.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TitleLbl.Location = new System.Drawing.Point(196, 9);
            this.TitleLbl.Name = "TitleLbl";
            this.TitleLbl.Size = new System.Drawing.Size(266, 38);
            this.TitleLbl.TabIndex = 0;
            this.TitleLbl.Text = "أسعار العملات اليومية";
            // 
            // DateLbl
            // 
            this.DateLbl.AutoSize = true;
            this.DateLbl.Location = new System.Drawing.Point(85, 80);
            this.DateLbl.Name = "DateLbl";
            this.DateLbl.Size = new System.Drawing.Size(54, 23);
            this.DateLbl.TabIndex = 1;
            this.DateLbl.Text = "التاريخ";
            this.DateLbl.Click += new System.EventHandler(this.DateLbl_Click);
            // 
            // InfoLbl
            // 
            this.InfoLbl.AutoSize = true;
            this.InfoLbl.Location = new System.Drawing.Point(222, 456);
            this.InfoLbl.Name = "InfoLbl";
            this.InfoLbl.Size = new System.Drawing.Size(117, 23);
            this.InfoLbl.TabIndex = 2;
            this.InfoLbl.Text = "عدد العملات: 0";
            // 
            // DateCmb
            // 
            this.DateCmb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.DateCmb.FormattingEnabled = true;
            this.DateCmb.Location = new System.Drawing.Point(185, 72);
            this.DateCmb.Name = "DateCmb";
            this.DateCmb.Size = new System.Drawing.Size(200, 31);
            this.DateCmb.TabIndex = 3;
            this.DateCmb.SelectedIndexChanged += new System.EventHandler(this.DateCmb_SelectedIndexChanged);
            // 
            // ImportBtn
            // 
            this.ImportBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(78)))), ((int)(((byte)(121)))));
            this.ImportBtn.FlatAppearance.BorderSize = 0;
            this.ImportBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ImportBtn.ForeColor = System.Drawing.Color.White;
            this.ImportBtn.Location = new System.Drawing.Point(479, 71);
            this.ImportBtn.Name = "ImportBtn";
            this.ImportBtn.Size = new System.Drawing.Size(160, 32);
            this.ImportBtn.TabIndex = 4;
            this.ImportBtn.Text = "استيراد JSON";
            this.ImportBtn.UseVisualStyleBackColor = false;
            this.ImportBtn.Click += new System.EventHandler(this.ImportBtn_Click);
            // 
            // RatesGrid
            // 
            this.RatesGrid.AllowUserToAddRows = false;
            this.RatesGrid.AllowUserToDeleteRows = false;
            this.RatesGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.RatesGrid.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(98)))));
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle7.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.RatesGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.RatesGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.RatesGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.CodeCol,
            this.NameCol,
            this.RateCol});
            this.RatesGrid.EnableHeadersVisualStyles = false;
            this.RatesGrid.Location = new System.Drawing.Point(23, 114);
            this.RatesGrid.Name = "RatesGrid";
            this.RatesGrid.ReadOnly = true;
            this.RatesGrid.RowHeadersVisible = false;
            this.RatesGrid.RowTemplate.Height = 24;
            this.RatesGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.RatesGrid.Size = new System.Drawing.Size(680, 330);
            this.RatesGrid.TabIndex = 5;
            // 
            // CodeCol
            // 
            this.CodeCol.DataPropertyName = "Code";
            this.CodeCol.HeaderText = "الرمز";
            this.CodeCol.Name = "CodeCol";
            this.CodeCol.ReadOnly = true;
            // 
            // NameCol
            // 
            this.NameCol.DataPropertyName = "Name";
            this.NameCol.HeaderText = "العملة";
            this.NameCol.Name = "NameCol";
            this.NameCol.ReadOnly = true;
            // 
            // RateCol
            // 
            this.RateCol.DataPropertyName = "Rate";
            dataGridViewCellStyle8.Format = "0.0000";
            this.RateCol.DefaultCellStyle = dataGridViewCellStyle8;
            this.RateCol.HeaderText = "لكل دولار";
            this.RateCol.Name = "RateCol";
            this.RateCol.ReadOnly = true;
            // 
            // RatesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(742, 503);
            this.Controls.Add(this.RatesGrid);
            this.Controls.Add(this.ImportBtn);
            this.Controls.Add(this.DateCmb);
            this.Controls.Add(this.InfoLbl);
            this.Controls.Add(this.DateLbl);
            this.Controls.Add(this.TitleLbl);
            this.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "RatesForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.Text = "RatesForm";
            ((System.ComponentModel.ISupportInitialize)(this.RatesGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label TitleLbl;
        private System.Windows.Forms.Label DateLbl;
        private System.Windows.Forms.Label InfoLbl;
        private System.Windows.Forms.ComboBox DateCmb;
        private System.Windows.Forms.Button ImportBtn;
        private System.Windows.Forms.DataGridView RatesGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn CodeCol;
        private System.Windows.Forms.DataGridViewTextBoxColumn NameCol;
        private System.Windows.Forms.DataGridViewTextBoxColumn RateCol;
    }
}
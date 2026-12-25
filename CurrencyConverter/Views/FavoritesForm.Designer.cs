namespace CurrencyConverter.Views
{
    partial class FavoritesForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.TitleLbl = new System.Windows.Forms.Label();
            this.HintLbl = new System.Windows.Forms.Label();
            this.UsePairBtn = new System.Windows.Forms.Button();
            this.DeleteBtn = new System.Windows.Forms.Button();
            this.FavoritesGrid = new System.Windows.Forms.DataGridView();
            this.FromCol = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ToCol = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.FavoritesGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // TitleLbl
            // 
            this.TitleLbl.AutoSize = true;
            this.TitleLbl.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TitleLbl.Location = new System.Drawing.Point(75, 27);
            this.TitleLbl.Name = "TitleLbl";
            this.TitleLbl.Size = new System.Drawing.Size(230, 38);
            this.TitleLbl.TabIndex = 0;
            this.TitleLbl.Text = "التحويلات المفضلة";
            // 
            // HintLbl
            // 
            this.HintLbl.AutoSize = true;
            this.HintLbl.Location = new System.Drawing.Point(78, 404);
            this.HintLbl.Name = "HintLbl";
            this.HintLbl.Size = new System.Drawing.Size(312, 23);
            this.HintLbl.TabIndex = 1;
            this.HintLbl.Text = "انقر نقراً مزدوجاً على الصف لاستخدام الزوج";
            // 
            // UsePairBtn
            // 
            this.UsePairBtn.Location = new System.Drawing.Point(135, 103);
            this.UsePairBtn.Name = "UsePairBtn";
            this.UsePairBtn.Size = new System.Drawing.Size(170, 32);
            this.UsePairBtn.TabIndex = 2;
            this.UsePairBtn.Text = "استخدام الزوج";
            this.UsePairBtn.UseVisualStyleBackColor = true;
            this.UsePairBtn.Click += new System.EventHandler(this.UsePairBtn_Click);
            // 
            // DeleteBtn
            // 
            this.DeleteBtn.Location = new System.Drawing.Point(435, 103);
            this.DeleteBtn.Name = "DeleteBtn";
            this.DeleteBtn.Size = new System.Drawing.Size(170, 32);
            this.DeleteBtn.TabIndex = 3;
            this.DeleteBtn.Text = "حذف المحدد";
            this.DeleteBtn.UseVisualStyleBackColor = true;
            this.DeleteBtn.Click += new System.EventHandler(this.DeleteBtn_Click);
            // 
            // FavoritesGrid
            // 
            this.FavoritesGrid.AllowUserToAddRows = false;
            this.FavoritesGrid.AllowUserToDeleteRows = false;
            this.FavoritesGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.FavoritesGrid.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(95)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.FavoritesGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.FavoritesGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.FavoritesGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.FromCol,
            this.ToCol});
            this.FavoritesGrid.EnableHeadersVisualStyles = false;
            this.FavoritesGrid.Location = new System.Drawing.Point(179, 161);
            this.FavoritesGrid.MultiSelect = false;
            this.FavoritesGrid.Name = "FavoritesGrid";
            this.FavoritesGrid.ReadOnly = true;
            this.FavoritesGrid.RowHeadersVisible = false;
            this.FavoritesGrid.RowTemplate.Height = 24;
            this.FavoritesGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.FavoritesGrid.Size = new System.Drawing.Size(407, 229);
            this.FavoritesGrid.TabIndex = 4;
            this.FavoritesGrid.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.FavoritesGrid_CellDoubleClick);
            // 
            // FromCol
            // 
            this.FromCol.DataPropertyName = "Item1";
            this.FromCol.HeaderText = "من عملة";
            this.FromCol.Name = "FromCol";
            this.FromCol.ReadOnly = true;
            // 
            // ToCol
            // 
            this.ToCol.DataPropertyName = "Item2";
            this.ToCol.HeaderText = "إلى عملة";
            this.ToCol.Name = "ToCol";
            this.ToCol.ReadOnly = true;
            // 
            // FavoritesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(742, 503);
            this.Controls.Add(this.FavoritesGrid);
            this.Controls.Add(this.DeleteBtn);
            this.Controls.Add(this.UsePairBtn);
            this.Controls.Add(this.HintLbl);
            this.Controls.Add(this.TitleLbl);
            this.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "FavoritesForm";
            this.Text = "FavoritesForm";
            ((System.ComponentModel.ISupportInitialize)(this.FavoritesGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label TitleLbl;
        private System.Windows.Forms.Label HintLbl;
        private System.Windows.Forms.Button UsePairBtn;
        private System.Windows.Forms.Button DeleteBtn;
        private System.Windows.Forms.DataGridView FavoritesGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn FromCol;
        private System.Windows.Forms.DataGridViewTextBoxColumn ToCol;
    }
}
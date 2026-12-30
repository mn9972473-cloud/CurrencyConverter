namespace CurrencyConverter
{
    partial class FavoritesForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.titleLabel = new System.Windows.Forms.Label();
            this.useButton = new System.Windows.Forms.Button();
            this.deleteButton = new System.Windows.Forms.Button();
            this.favoritesGrid = new System.Windows.Forms.DataGridView();
            this.fromColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.toColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.hintLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.favoritesGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // titleLabel
            // 
            this.titleLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(55)))), ((int)(((byte)(94)))));
            this.titleLabel.Text = "التحويلات المفضلة";
            this.titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.titleLabel.Location = new System.Drawing.Point(30, 20);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(710, 40);
            this.titleLabel.TabIndex = 0;
            // 
            // useButton
            // 
            this.useButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.useButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(107)))), ((int)(((byte)(160)))));
            this.useButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.useButton.ForeColor = System.Drawing.Color.White;
            this.useButton.Text = "استخدام الزوج";
            this.useButton.UseVisualStyleBackColor = false;
            this.useButton.Location = new System.Drawing.Point(560, 72);
            this.useButton.Name = "useButton";
            this.useButton.Size = new System.Drawing.Size(180, 34);
            this.useButton.TabIndex = 1;
            this.useButton.Click += new System.EventHandler(this.useButton_Click);
            // 
            // deleteButton
            // 
            this.deleteButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.deleteButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(107)))), ((int)(((byte)(160)))));
            this.deleteButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.deleteButton.ForeColor = System.Drawing.Color.White;
            this.deleteButton.Text = "حذف المحدد";
            this.deleteButton.UseVisualStyleBackColor = false;
            this.deleteButton.Location = new System.Drawing.Point(370, 72);
            this.deleteButton.Name = "deleteButton";
            this.deleteButton.Size = new System.Drawing.Size(180, 34);
            this.deleteButton.TabIndex = 2;
            this.deleteButton.Click += new System.EventHandler(this.deleteButton_Click);
            // 
            // favoritesGrid
            // 
            this.favoritesGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.fromColumn,
            this.toColumn});
            this.favoritesGrid.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.favoritesGrid.AllowUserToAddRows = false;
            this.favoritesGrid.AllowUserToDeleteRows = false;
            this.favoritesGrid.AllowUserToResizeRows = false;
            this.favoritesGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.favoritesGrid.BackgroundColor = System.Drawing.Color.White;
            this.favoritesGrid.ColumnHeadersHeight = 34;
            this.favoritesGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.favoritesGrid.MultiSelect = false;
            this.favoritesGrid.ReadOnly = true;
            this.favoritesGrid.RowHeadersVisible = false;
            this.favoritesGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.favoritesGrid.Location = new System.Drawing.Point(30, 122);
            this.favoritesGrid.Name = "favoritesGrid";
            this.favoritesGrid.Size = new System.Drawing.Size(710, 410);
            this.favoritesGrid.RowTemplate.Height = 30;
            this.favoritesGrid.TabIndex = 3;
            this.favoritesGrid.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.favoritesGrid_CellDoubleClick);
            // 
            // fromColumn
            // 
            this.fromColumn.DataPropertyName = "Item1";
            this.fromColumn.HeaderText = "من عملة";
            this.fromColumn.Name = "fromColumn";
            this.fromColumn.ReadOnly = true;
            // 
            // toColumn
            // 
            this.toColumn.DataPropertyName = "Item2";
            this.toColumn.HeaderText = "إلى عملة";
            this.toColumn.Name = "toColumn";
            this.toColumn.ReadOnly = true;
            // 
            // hintLabel
            // 
            this.hintLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.hintLabel.Text = "انقر نقراً مزدوجاً على الصف لاستخدام الزوج";
            this.hintLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.hintLabel.Location = new System.Drawing.Point(30, 545);
            this.hintLabel.Name = "hintLabel";
            this.hintLabel.Size = new System.Drawing.Size(710, 30);
            this.hintLabel.TabIndex = 4;
            // 
            // FavoritesForm
            // 
            this.ClientSize = new System.Drawing.Size(770, 600);
            this.Controls.Add(this.titleLabel);
            this.Controls.Add(this.useButton);
            this.Controls.Add(this.deleteButton);
            this.Controls.Add(this.favoritesGrid);
            this.Controls.Add(this.hintLabel);
            this.Name = "FavoritesForm";
            ((System.ComponentModel.ISupportInitialize)(this.favoritesGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Button useButton;
        private System.Windows.Forms.Button deleteButton;
        private System.Windows.Forms.DataGridView favoritesGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn fromColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn toColumn;
        private System.Windows.Forms.Label hintLabel;
    }
}

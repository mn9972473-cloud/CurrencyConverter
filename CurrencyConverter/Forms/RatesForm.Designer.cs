namespace CurrencyConverter
{
    partial class RatesForm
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
            this.dateLabel = new System.Windows.Forms.Label();
            this.dateComboBox = new System.Windows.Forms.ComboBox();
            this.importButton = new System.Windows.Forms.Button();
            this.ratesGrid = new System.Windows.Forms.DataGridView();
            this.codeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.rateColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.infoLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.ratesGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // titleLabel
            // 
            this.titleLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(55)))), ((int)(((byte)(94)))));
            this.titleLabel.Text = "أسعار العملات اليومية";
            this.titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.titleLabel.Location = new System.Drawing.Point(30, 20);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(710, 40);
            this.titleLabel.TabIndex = 0;
            // 
            // dateLabel
            // 
            this.dateLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.dateLabel.Text = "التاريخ";
            this.dateLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.dateLabel.Location = new System.Drawing.Point(670, 75);
            this.dateLabel.Name = "dateLabel";
            this.dateLabel.Size = new System.Drawing.Size(70, 28);
            this.dateLabel.TabIndex = 1;
            // 
            // dateComboBox
            // 
            this.dateComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.dateComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.dateComboBox.FormattingEnabled = true;
            this.dateComboBox.FormatString = "dd-MM-yyyy";
            this.dateComboBox.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.dateComboBox.Location = new System.Drawing.Point(490, 75);
            this.dateComboBox.Name = "dateComboBox";
            this.dateComboBox.Size = new System.Drawing.Size(170, 28);
            this.dateComboBox.TabIndex = 2;
            this.dateComboBox.SelectedIndexChanged += new System.EventHandler(this.dateComboBox_SelectedIndexChanged);
            // 
            // importButton
            // 
            this.importButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.importButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(107)))), ((int)(((byte)(160)))));
            this.importButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.importButton.ForeColor = System.Drawing.Color.White;
            this.importButton.Text = "استيراد JSON";
            this.importButton.UseVisualStyleBackColor = false;
            this.importButton.Location = new System.Drawing.Point(30, 72);
            this.importButton.Name = "importButton";
            this.importButton.Size = new System.Drawing.Size(180, 34);
            this.importButton.TabIndex = 3;
            this.importButton.Click += new System.EventHandler(this.importButton_Click);
            // 
            // ratesGrid
            // 
            this.ratesGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.codeColumn,
            this.nameColumn,
            this.rateColumn});
            this.ratesGrid.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.ratesGrid.AllowUserToAddRows = false;
            this.ratesGrid.AllowUserToDeleteRows = false;
            this.ratesGrid.AllowUserToResizeRows = false;
            this.ratesGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.ratesGrid.BackgroundColor = System.Drawing.Color.White;
            this.ratesGrid.ColumnHeadersHeight = 34;
            this.ratesGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.ratesGrid.MultiSelect = false;
            this.ratesGrid.ReadOnly = true;
            this.ratesGrid.RowHeadersVisible = false;
            this.ratesGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.ratesGrid.Location = new System.Drawing.Point(30, 122);
            this.ratesGrid.Name = "ratesGrid";
            this.ratesGrid.Size = new System.Drawing.Size(710, 410);
            this.ratesGrid.RowTemplate.Height = 30;
            this.ratesGrid.TabIndex = 4;
            // 
            // codeColumn
            // 
            this.codeColumn.DataPropertyName = "Code";
            this.codeColumn.HeaderText = "الرمز";
            this.codeColumn.Name = "codeColumn";
            this.codeColumn.ReadOnly = true;
            // 
            // nameColumn
            // 
            this.nameColumn.DataPropertyName = "Name";
            this.nameColumn.HeaderText = "العملة";
            this.nameColumn.Name = "nameColumn";
            this.nameColumn.ReadOnly = true;
            // 
            // rateColumn
            // 
            this.rateColumn.DataPropertyName = "Rate";
            this.rateColumn.HeaderText = "لكل دولار";
            this.rateColumn.Name = "rateColumn";
            this.rateColumn.ReadOnly = true;
            // 
            // infoLabel
            // 
            this.infoLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.infoLabel.Text = "";
            this.infoLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.infoLabel.Location = new System.Drawing.Point(30, 545);
            this.infoLabel.Name = "infoLabel";
            this.infoLabel.Size = new System.Drawing.Size(710, 30);
            this.infoLabel.TabIndex = 5;
            // 
            // RatesForm
            // 
            this.ClientSize = new System.Drawing.Size(770, 600);
            this.Controls.Add(this.titleLabel);
            this.Controls.Add(this.dateLabel);
            this.Controls.Add(this.dateComboBox);
            this.Controls.Add(this.importButton);
            this.Controls.Add(this.ratesGrid);
            this.Controls.Add(this.infoLabel);
            this.Name = "RatesForm";
            ((System.ComponentModel.ISupportInitialize)(this.ratesGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label dateLabel;
        private System.Windows.Forms.ComboBox dateComboBox;
        private System.Windows.Forms.Button importButton;
        private System.Windows.Forms.DataGridView ratesGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn codeColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn nameColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn rateColumn;
        private System.Windows.Forms.Label infoLabel;
    }
}

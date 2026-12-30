namespace CurrencyConverter
{
    partial class ConvertForm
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
            this.fromLabel = new System.Windows.Forms.Label();
            this.fromComboBox = new System.Windows.Forms.ComboBox();
            this.amountLabel = new System.Windows.Forms.Label();
            this.amountTextBox = new System.Windows.Forms.TextBox();
            this.swapButton = new System.Windows.Forms.Button();
            this.toLabel = new System.Windows.Forms.Label();
            this.toComboBox = new System.Windows.Forms.ComboBox();
            this.resultLabel = new System.Windows.Forms.Label();
            this.resultTextBox = new System.Windows.Forms.TextBox();
            this.addFavoriteButton = new System.Windows.Forms.Button();
            this.convertButton = new System.Windows.Forms.Button();
            this.rateLabel = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // titleLabel
            // 
            this.titleLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(55)))), ((int)(((byte)(94)))));
            this.titleLabel.Text = "تحويل العملات";
            this.titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.titleLabel.Location = new System.Drawing.Point(30, 20);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(710, 40);
            this.titleLabel.TabIndex = 0;
            // 
            // dateLabel
            // 
            this.dateLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dateLabel.Text = "";
            this.dateLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.dateLabel.Location = new System.Drawing.Point(30, 62);
            this.dateLabel.Name = "dateLabel";
            this.dateLabel.Size = new System.Drawing.Size(710, 28);
            this.dateLabel.TabIndex = 1;
            // 
            // fromLabel
            // 
            this.fromLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.fromLabel.Text = "من عملة";
            this.fromLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.fromLabel.Location = new System.Drawing.Point(600, 110);
            this.fromLabel.Name = "fromLabel";
            this.fromLabel.Size = new System.Drawing.Size(140, 28);
            this.fromLabel.TabIndex = 2;
            // 
            // fromComboBox
            // 
            this.fromComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.fromComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.fromComboBox.FormattingEnabled = true;
            this.fromComboBox.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.fromComboBox.Location = new System.Drawing.Point(270, 110);
            this.fromComboBox.Name = "fromComboBox";
            this.fromComboBox.Size = new System.Drawing.Size(320, 28);
            this.fromComboBox.TabIndex = 3;
            this.fromComboBox.SelectedIndexChanged += new System.EventHandler(this.input_Changed);
            // 
            // amountLabel
            // 
            this.amountLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.amountLabel.Text = "المبلغ";
            this.amountLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.amountLabel.Location = new System.Drawing.Point(600, 155);
            this.amountLabel.Name = "amountLabel";
            this.amountLabel.Size = new System.Drawing.Size(140, 28);
            this.amountLabel.TabIndex = 4;
            // 
            // amountTextBox
            // 
            this.amountTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.amountTextBox.MaxLength = 15;
            this.amountTextBox.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.amountTextBox.Text = "100";
            this.amountTextBox.Location = new System.Drawing.Point(270, 155);
            this.amountTextBox.Name = "amountTextBox";
            this.amountTextBox.Size = new System.Drawing.Size(320, 27);
            this.amountTextBox.TabIndex = 5;
            this.amountTextBox.TextChanged += new System.EventHandler(this.input_Changed);
            // 
            // swapButton
            // 
            this.swapButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.swapButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(107)))), ((int)(((byte)(160)))));
            this.swapButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.swapButton.ForeColor = System.Drawing.Color.White;
            this.swapButton.Text = "تبديل العملات";
            this.swapButton.UseVisualStyleBackColor = false;
            this.swapButton.Location = new System.Drawing.Point(270, 197);
            this.swapButton.Name = "swapButton";
            this.swapButton.Size = new System.Drawing.Size(320, 34);
            this.swapButton.TabIndex = 6;
            this.swapButton.Click += new System.EventHandler(this.swapButton_Click);
            // 
            // toLabel
            // 
            this.toLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.toLabel.Text = "إلى عملة";
            this.toLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.toLabel.Location = new System.Drawing.Point(600, 247);
            this.toLabel.Name = "toLabel";
            this.toLabel.Size = new System.Drawing.Size(140, 28);
            this.toLabel.TabIndex = 7;
            // 
            // toComboBox
            // 
            this.toComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.toComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.toComboBox.FormattingEnabled = true;
            this.toComboBox.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.toComboBox.Location = new System.Drawing.Point(270, 247);
            this.toComboBox.Name = "toComboBox";
            this.toComboBox.Size = new System.Drawing.Size(320, 28);
            this.toComboBox.TabIndex = 8;
            this.toComboBox.SelectedIndexChanged += new System.EventHandler(this.input_Changed);
            // 
            // resultLabel
            // 
            this.resultLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.resultLabel.Text = "المبلغ بعد التحويل";
            this.resultLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.resultLabel.Location = new System.Drawing.Point(600, 292);
            this.resultLabel.Name = "resultLabel";
            this.resultLabel.Size = new System.Drawing.Size(140, 28);
            this.resultLabel.TabIndex = 9;
            // 
            // resultTextBox
            // 
            this.resultTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.resultTextBox.ReadOnly = true;
            this.resultTextBox.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.resultTextBox.Location = new System.Drawing.Point(270, 292);
            this.resultTextBox.Name = "resultTextBox";
            this.resultTextBox.Size = new System.Drawing.Size(320, 27);
            this.resultTextBox.TabIndex = 10;
            // 
            // addFavoriteButton
            // 
            this.addFavoriteButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.addFavoriteButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(107)))), ((int)(((byte)(160)))));
            this.addFavoriteButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.addFavoriteButton.ForeColor = System.Drawing.Color.White;
            this.addFavoriteButton.Text = "إضافة للمفضلة";
            this.addFavoriteButton.UseVisualStyleBackColor = false;
            this.addFavoriteButton.Location = new System.Drawing.Point(435, 340);
            this.addFavoriteButton.Name = "addFavoriteButton";
            this.addFavoriteButton.Size = new System.Drawing.Size(155, 34);
            this.addFavoriteButton.TabIndex = 11;
            this.addFavoriteButton.Click += new System.EventHandler(this.addFavoriteButton_Click);
            // 
            // convertButton
            // 
            this.convertButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.convertButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(107)))), ((int)(((byte)(160)))));
            this.convertButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.convertButton.ForeColor = System.Drawing.Color.White;
            this.convertButton.Text = "تحويل";
            this.convertButton.UseVisualStyleBackColor = false;
            this.convertButton.Location = new System.Drawing.Point(270, 340);
            this.convertButton.Name = "convertButton";
            this.convertButton.Size = new System.Drawing.Size(155, 34);
            this.convertButton.TabIndex = 12;
            this.convertButton.Click += new System.EventHandler(this.convertButton_Click);
            // 
            // rateLabel
            // 
            this.rateLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.rateLabel.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.rateLabel.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.rateLabel.Text = "";
            this.rateLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rateLabel.Location = new System.Drawing.Point(270, 390);
            this.rateLabel.Name = "rateLabel";
            this.rateLabel.Size = new System.Drawing.Size(320, 30);
            this.rateLabel.TabIndex = 13;
            // 
            // ConvertForm
            // 
            this.ClientSize = new System.Drawing.Size(770, 600);
            this.Controls.Add(this.titleLabel);
            this.Controls.Add(this.dateLabel);
            this.Controls.Add(this.fromLabel);
            this.Controls.Add(this.fromComboBox);
            this.Controls.Add(this.amountLabel);
            this.Controls.Add(this.amountTextBox);
            this.Controls.Add(this.swapButton);
            this.Controls.Add(this.toLabel);
            this.Controls.Add(this.toComboBox);
            this.Controls.Add(this.resultLabel);
            this.Controls.Add(this.resultTextBox);
            this.Controls.Add(this.addFavoriteButton);
            this.Controls.Add(this.convertButton);
            this.Controls.Add(this.rateLabel);
            this.Name = "ConvertForm";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label dateLabel;
        private System.Windows.Forms.Label fromLabel;
        private System.Windows.Forms.ComboBox fromComboBox;
        private System.Windows.Forms.Label amountLabel;
        private System.Windows.Forms.TextBox amountTextBox;
        private System.Windows.Forms.Button swapButton;
        private System.Windows.Forms.Label toLabel;
        private System.Windows.Forms.ComboBox toComboBox;
        private System.Windows.Forms.Label resultLabel;
        private System.Windows.Forms.TextBox resultTextBox;
        private System.Windows.Forms.Button addFavoriteButton;
        private System.Windows.Forms.Button convertButton;
        private System.Windows.Forms.Label rateLabel;
    }
}

namespace CurrencyConverter
{
    partial class HistoryForm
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.titleLabel = new System.Windows.Forms.Label();
            this.fromLabel = new System.Windows.Forms.Label();
            this.fromComboBox = new System.Windows.Forms.ComboBox();
            this.toLabel = new System.Windows.Forms.Label();
            this.toComboBox = new System.Windows.Forms.ComboBox();
            this.currencyLabel = new System.Windows.Forms.Label();
            this.currencyComboBox = new System.Windows.Forms.ComboBox();
            this.showButton = new System.Windows.Forms.Button();
            this.ratesChart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.statsLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.ratesChart)).BeginInit();
            this.SuspendLayout();
            // 
            // titleLabel
            // 
            this.titleLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(55)))), ((int)(((byte)(94)))));
            this.titleLabel.Text = "التحليل التاريخي مقابل الدولار";
            this.titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.titleLabel.Location = new System.Drawing.Point(30, 20);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(710, 40);
            this.titleLabel.TabIndex = 0;
            // 
            // fromLabel
            // 
            this.fromLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.fromLabel.Text = "من تاريخ";
            this.fromLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.fromLabel.Location = new System.Drawing.Point(660, 72);
            this.fromLabel.Name = "fromLabel";
            this.fromLabel.Size = new System.Drawing.Size(80, 28);
            this.fromLabel.TabIndex = 1;
            // 
            // fromComboBox
            // 
            this.fromComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.fromComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.fromComboBox.FormattingEnabled = true;
            this.fromComboBox.FormatString = "dd-MM-yyyy";
            this.fromComboBox.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.fromComboBox.Location = new System.Drawing.Point(505, 72);
            this.fromComboBox.Name = "fromComboBox";
            this.fromComboBox.Size = new System.Drawing.Size(150, 28);
            this.fromComboBox.TabIndex = 2;
            // 
            // toLabel
            // 
            this.toLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.toLabel.Text = "إلى تاريخ";
            this.toLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.toLabel.Location = new System.Drawing.Point(660, 114);
            this.toLabel.Name = "toLabel";
            this.toLabel.Size = new System.Drawing.Size(80, 28);
            this.toLabel.TabIndex = 3;
            // 
            // toComboBox
            // 
            this.toComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.toComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.toComboBox.FormattingEnabled = true;
            this.toComboBox.FormatString = "dd-MM-yyyy";
            this.toComboBox.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.toComboBox.Location = new System.Drawing.Point(505, 114);
            this.toComboBox.Name = "toComboBox";
            this.toComboBox.Size = new System.Drawing.Size(150, 28);
            this.toComboBox.TabIndex = 4;
            // 
            // currencyLabel
            // 
            this.currencyLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.currencyLabel.Text = "العملة";
            this.currencyLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.currencyLabel.Location = new System.Drawing.Point(400, 72);
            this.currencyLabel.Name = "currencyLabel";
            this.currencyLabel.Size = new System.Drawing.Size(70, 28);
            this.currencyLabel.TabIndex = 5;
            // 
            // currencyComboBox
            // 
            this.currencyComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.currencyComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.currencyComboBox.FormattingEnabled = true;
            this.currencyComboBox.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.currencyComboBox.Location = new System.Drawing.Point(240, 72);
            this.currencyComboBox.Name = "currencyComboBox";
            this.currencyComboBox.Size = new System.Drawing.Size(150, 28);
            this.currencyComboBox.TabIndex = 6;
            // 
            // showButton
            // 
            this.showButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.showButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(107)))), ((int)(((byte)(160)))));
            this.showButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.showButton.ForeColor = System.Drawing.Color.White;
            this.showButton.Text = "عرض الرسم";
            this.showButton.UseVisualStyleBackColor = false;
            this.showButton.Location = new System.Drawing.Point(240, 110);
            this.showButton.Name = "showButton";
            this.showButton.Size = new System.Drawing.Size(150, 34);
            this.showButton.TabIndex = 7;
            this.showButton.Click += new System.EventHandler(this.showButton_Click);
            // 
            // ratesChart
            // 
            chartArea1.AxisX.IntervalType = System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.Days;
            chartArea1.AxisX.LabelStyle.Format = "dd-MM-yyyy";
            chartArea1.AxisX.MajorGrid.LineColor = System.Drawing.Color.Gainsboro;
            chartArea1.AxisX.TitleFont = new System.Drawing.Font("Segoe UI", 10F);
            chartArea1.AxisX.Title = "التاريخ";
            chartArea1.AxisY.IsStartedFromZero = false;
            chartArea1.AxisY.LabelStyle.Format = "0.0000";
            chartArea1.AxisY.MajorGrid.LineColor = System.Drawing.Color.Gainsboro;
            chartArea1.AxisY.TitleFont = new System.Drawing.Font("Segoe UI", 10F);
            chartArea1.AxisY.Title = "عدد الوحدات لكل دولار";
            chartArea1.Name = "ChartArea1";
            this.ratesChart.ChartAreas.Add(chartArea1);
            series1.BorderWidth = 3;
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series1.Color = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(107)))), ((int)(((byte)(160)))));
            series1.MarkerSize = 8;
            series1.MarkerStyle = System.Windows.Forms.DataVisualization.Charting.MarkerStyle.Circle;
            series1.Name = "Rates";
            series1.XValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.Date;
            this.ratesChart.Series.Add(series1);
            this.ratesChart.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.ratesChart.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.ratesChart.Location = new System.Drawing.Point(30, 160);
            this.ratesChart.Name = "ratesChart";
            this.ratesChart.Size = new System.Drawing.Size(710, 375);
            this.ratesChart.TabIndex = 8;
            // 
            // statsLabel
            // 
            this.statsLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.statsLabel.Text = "";
            this.statsLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.statsLabel.Location = new System.Drawing.Point(30, 545);
            this.statsLabel.Name = "statsLabel";
            this.statsLabel.Size = new System.Drawing.Size(710, 30);
            this.statsLabel.TabIndex = 9;
            // 
            // HistoryForm
            // 
            this.ClientSize = new System.Drawing.Size(770, 600);
            this.Controls.Add(this.titleLabel);
            this.Controls.Add(this.fromLabel);
            this.Controls.Add(this.fromComboBox);
            this.Controls.Add(this.toLabel);
            this.Controls.Add(this.toComboBox);
            this.Controls.Add(this.currencyLabel);
            this.Controls.Add(this.currencyComboBox);
            this.Controls.Add(this.showButton);
            this.Controls.Add(this.ratesChart);
            this.Controls.Add(this.statsLabel);
            this.Name = "HistoryForm";
            ((System.ComponentModel.ISupportInitialize)(this.ratesChart)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label fromLabel;
        private System.Windows.Forms.ComboBox fromComboBox;
        private System.Windows.Forms.Label toLabel;
        private System.Windows.Forms.ComboBox toComboBox;
        private System.Windows.Forms.Label currencyLabel;
        private System.Windows.Forms.ComboBox currencyComboBox;
        private System.Windows.Forms.Button showButton;
        private System.Windows.Forms.DataVisualization.Charting.Chart ratesChart;
        private System.Windows.Forms.Label statsLabel;
    }
}

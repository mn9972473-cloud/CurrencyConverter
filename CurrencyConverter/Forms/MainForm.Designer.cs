namespace CurrencyConverter
{
    partial class MainForm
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
            this.contentPanel = new System.Windows.Forms.Panel();
            this.sidePanel = new System.Windows.Forms.Panel();
            this.logoutButton = new System.Windows.Forms.Button();
            this.historyButton = new System.Windows.Forms.Button();
            this.favoritesButton = new System.Windows.Forms.Button();
            this.convertButton = new System.Windows.Forms.Button();
            this.ratesButton = new System.Windows.Forms.Button();
            this.homeButton = new System.Windows.Forms.Button();
            this.menuButton = new System.Windows.Forms.Button();
            this.contentPanel.SuspendLayout();
            this.sidePanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // contentPanel
            // 
            this.contentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(246)))), ((int)(((byte)(250)))));
            this.contentPanel.Location = new System.Drawing.Point(0, 0);
            this.contentPanel.Name = "contentPanel";
            this.contentPanel.Size = new System.Drawing.Size(770, 600);
            this.contentPanel.TabIndex = 0;
            // 
            // sidePanel
            // 
            this.sidePanel.Controls.Add(this.logoutButton);
            this.sidePanel.Controls.Add(this.historyButton);
            this.sidePanel.Controls.Add(this.favoritesButton);
            this.sidePanel.Controls.Add(this.convertButton);
            this.sidePanel.Controls.Add(this.ratesButton);
            this.sidePanel.Controls.Add(this.homeButton);
            this.sidePanel.Controls.Add(this.menuButton);
            this.sidePanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(55)))), ((int)(((byte)(94)))));
            this.sidePanel.Dock = System.Windows.Forms.DockStyle.Right;
            this.sidePanel.Location = new System.Drawing.Point(770, 0);
            this.sidePanel.Name = "sidePanel";
            this.sidePanel.Size = new System.Drawing.Size(190, 600);
            this.sidePanel.TabIndex = 1;
            // 
            // logoutButton
            // 
            this.logoutButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(55)))), ((int)(((byte)(94)))));
            this.logoutButton.Dock = System.Windows.Forms.DockStyle.Top;
            this.logoutButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.logoutButton.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.logoutButton.ForeColor = System.Drawing.Color.White;
            this.logoutButton.Text = "تسجيل الخروج";
            this.logoutButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.logoutButton.UseVisualStyleBackColor = false;
            this.logoutButton.Location = new System.Drawing.Point(0, 276);
            this.logoutButton.Name = "logoutButton";
            this.logoutButton.Size = new System.Drawing.Size(190, 46);
            this.logoutButton.FlatAppearance.BorderSize = 0;
            this.logoutButton.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.logoutButton.TabIndex = 6;
            this.logoutButton.Click += new System.EventHandler(this.logoutButton_Click);
            // 
            // historyButton
            // 
            this.historyButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(55)))), ((int)(((byte)(94)))));
            this.historyButton.Dock = System.Windows.Forms.DockStyle.Top;
            this.historyButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.historyButton.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.historyButton.ForeColor = System.Drawing.Color.White;
            this.historyButton.Text = "التحليل التاريخي";
            this.historyButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.historyButton.UseVisualStyleBackColor = false;
            this.historyButton.Location = new System.Drawing.Point(0, 230);
            this.historyButton.Name = "historyButton";
            this.historyButton.Size = new System.Drawing.Size(190, 46);
            this.historyButton.FlatAppearance.BorderSize = 0;
            this.historyButton.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.historyButton.TabIndex = 5;
            this.historyButton.Click += new System.EventHandler(this.historyButton_Click);
            // 
            // favoritesButton
            // 
            this.favoritesButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(55)))), ((int)(((byte)(94)))));
            this.favoritesButton.Dock = System.Windows.Forms.DockStyle.Top;
            this.favoritesButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.favoritesButton.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.favoritesButton.ForeColor = System.Drawing.Color.White;
            this.favoritesButton.Text = "المفضلة";
            this.favoritesButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.favoritesButton.UseVisualStyleBackColor = false;
            this.favoritesButton.Location = new System.Drawing.Point(0, 184);
            this.favoritesButton.Name = "favoritesButton";
            this.favoritesButton.Size = new System.Drawing.Size(190, 46);
            this.favoritesButton.FlatAppearance.BorderSize = 0;
            this.favoritesButton.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.favoritesButton.TabIndex = 4;
            this.favoritesButton.Click += new System.EventHandler(this.favoritesButton_Click);
            // 
            // convertButton
            // 
            this.convertButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(55)))), ((int)(((byte)(94)))));
            this.convertButton.Dock = System.Windows.Forms.DockStyle.Top;
            this.convertButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.convertButton.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.convertButton.ForeColor = System.Drawing.Color.White;
            this.convertButton.Text = "تحويل العملات";
            this.convertButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.convertButton.UseVisualStyleBackColor = false;
            this.convertButton.Location = new System.Drawing.Point(0, 138);
            this.convertButton.Name = "convertButton";
            this.convertButton.Size = new System.Drawing.Size(190, 46);
            this.convertButton.FlatAppearance.BorderSize = 0;
            this.convertButton.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.convertButton.TabIndex = 3;
            this.convertButton.Click += new System.EventHandler(this.convertButton_Click);
            // 
            // ratesButton
            // 
            this.ratesButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(55)))), ((int)(((byte)(94)))));
            this.ratesButton.Dock = System.Windows.Forms.DockStyle.Top;
            this.ratesButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ratesButton.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.ratesButton.ForeColor = System.Drawing.Color.White;
            this.ratesButton.Text = "أسعار العملات";
            this.ratesButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ratesButton.UseVisualStyleBackColor = false;
            this.ratesButton.Location = new System.Drawing.Point(0, 92);
            this.ratesButton.Name = "ratesButton";
            this.ratesButton.Size = new System.Drawing.Size(190, 46);
            this.ratesButton.FlatAppearance.BorderSize = 0;
            this.ratesButton.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.ratesButton.TabIndex = 2;
            this.ratesButton.Click += new System.EventHandler(this.ratesButton_Click);
            // 
            // homeButton
            // 
            this.homeButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(55)))), ((int)(((byte)(94)))));
            this.homeButton.Dock = System.Windows.Forms.DockStyle.Top;
            this.homeButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.homeButton.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.homeButton.ForeColor = System.Drawing.Color.White;
            this.homeButton.Text = "الرئيسية";
            this.homeButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.homeButton.UseVisualStyleBackColor = false;
            this.homeButton.Location = new System.Drawing.Point(0, 46);
            this.homeButton.Name = "homeButton";
            this.homeButton.Size = new System.Drawing.Size(190, 46);
            this.homeButton.FlatAppearance.BorderSize = 0;
            this.homeButton.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.homeButton.TabIndex = 1;
            this.homeButton.Click += new System.EventHandler(this.homeButton_Click);
            // 
            // menuButton
            // 
            this.menuButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(55)))), ((int)(((byte)(94)))));
            this.menuButton.Dock = System.Windows.Forms.DockStyle.Top;
            this.menuButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.menuButton.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.menuButton.ForeColor = System.Drawing.Color.White;
            this.menuButton.Text = "☰  القائمة";
            this.menuButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.menuButton.UseVisualStyleBackColor = false;
            this.menuButton.Location = new System.Drawing.Point(0, 0);
            this.menuButton.Name = "menuButton";
            this.menuButton.Size = new System.Drawing.Size(190, 46);
            this.menuButton.FlatAppearance.BorderSize = 0;
            this.menuButton.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.menuButton.TabIndex = 0;
            this.menuButton.Click += new System.EventHandler(this.menuButton_Click);
            // 
            // MainForm
            // 
            this.ClientSize = new System.Drawing.Size(960, 600);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MinimumSize = new System.Drawing.Size(976, 639);
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Controls.Add(this.contentPanel);
            this.Controls.Add(this.sidePanel);
            this.Name = "MainForm";
            this.Text = "Currency Converter Application";
            this.contentPanel.ResumeLayout(false);
            this.sidePanel.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel contentPanel;
        private System.Windows.Forms.Panel sidePanel;
        private System.Windows.Forms.Button logoutButton;
        private System.Windows.Forms.Button historyButton;
        private System.Windows.Forms.Button favoritesButton;
        private System.Windows.Forms.Button convertButton;
        private System.Windows.Forms.Button ratesButton;
        private System.Windows.Forms.Button homeButton;
        private System.Windows.Forms.Button menuButton;
    }
}

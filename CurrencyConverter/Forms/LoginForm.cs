using System;
using System.Windows.Forms;

namespace CurrencyConverter
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void loginButton_Click(object sender, EventArgs e)
        {
            if (userNameTextBox.Text == "Admin" && passwordTextBox.Text == "123")
            {
                DialogResult = DialogResult.OK; // يغلق النافذة ويفتح الشاشة الرئيسية
            }
            else
            {
                BasePage.ShowMessage("اسم المستخدم أو كلمة المرور غير صحيحة");
                passwordTextBox.Clear();
                passwordTextBox.Focus();
            }
        }
    }
}

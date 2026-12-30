using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace CurrencyConverter
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            // أرقام وتواريخ بنفس الشكل على أي جهاز
            Application.CurrentCulture = CultureInfo.InvariantCulture;
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            RatesArchive archive = new RatesArchive(new JsonRatesReader());
            LoadDailyFiles(archive);

            // تتكرر الحلقة عند تسجيل الخروج، وتنتهي عند إغلاق البرنامج
            bool loggedOut = true;
            while (loggedOut)
            {
                using (LoginForm login = new LoginForm())
                {
                    if (login.ShowDialog() != DialogResult.OK)
                        return;
                }

                MainForm main = new MainForm(archive);
                Application.Run(main);
                loggedOut = main.LoggedOut;
            }
        }

        // تحميل الملفات اليومية المرفقة من مجلد Data
        static void LoadDailyFiles(RatesArchive archive)
        {
            string folder = Path.Combine(Application.StartupPath, "Data");
            if (!Directory.Exists(folder))
                return;

            List<string> errors = archive.LoadFiles(Directory.GetFiles(folder, "*.json"));
            if (errors.Count > 0)
                BasePage.ShowMessage(string.Join("\n", errors));
        }
    }
}

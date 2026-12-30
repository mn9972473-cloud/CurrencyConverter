using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace CurrencyConverter
{
    // أرشيف الأسعار: كل تاريخ مرتبط بأسعار ذلك اليوم
    public class RatesArchive
    {
        // SortedList ترتب الأيام حسب التاريخ تلقائياً
        private SortedList<DateTime, DailyRates> days = new SortedList<DateTime, DailyRates>();
        private IRatesReader reader;

        public RatesArchive(IRatesReader reader)
        {
            this.reader = reader;
        }

        public bool IsEmpty
        {
            get { return days.Count == 0; }
        }

        // أحدث يوم هو آخر عنصر لأن القائمة مرتبة
        public DailyRates Latest
        {
            get { return IsEmpty ? null : days.Values[days.Count - 1]; }
        }

        public List<DateTime> GetDates()
        {
            return days.Keys.ToList();
        }

        public DailyRates GetDay(DateTime date)
        {
            return days[date];
        }

        // تحميل عدة ملفات. الملف السليم يضاف، والملف الخاطئ ترجع رسالته في القائمة
        public List<string> LoadFiles(string[] paths)
        {
            List<string> errors = new List<string>();
            foreach (string path in paths)
            {
                try
                {
                    DailyRates day = reader.Read(path);
                    days[day.Date] = day;
                }
                catch (FormatException ex)
                {
                    errors.Add(Path.GetFileName(path) + ": " + ex.Message);
                }
            }
            return errors;
        }

        // رموز كل العملات في كل الأيام ما عدا الدولار
        public List<string> GetCodesWithoutDollar()
        {
            List<string> codes = new List<string>();
            foreach (DailyRates day in days.Values)
            {
                foreach (string code in day.Rates.Keys)
                {
                    if (code != "USD" && !codes.Contains(code))
                        codes.Add(code);
                }
            }
            return codes;
        }

        // أسعار عملة خلال فترة. اليوم غير الموجود لا يضاف له أي سعر
        public RateHistory GetHistory(string code, DateTime from, DateTime to)
        {
            List<RatePoint> points = new List<RatePoint>();
            foreach (DailyRates day in days.Values)
            {
                if (day.Date >= from && day.Date <= to && day.Rates.ContainsKey(code))
                    points.Add(new RatePoint { Date = day.Date, Rate = day.Rates[code] });
            }
            return new RateHistory(points);
        }
    }
}

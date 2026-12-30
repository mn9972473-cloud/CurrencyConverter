using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Web.Script.Serialization;

namespace CurrencyConverter
{
    // يقرأ ملف JSON ويتحقق من محتواه
    public class JsonRatesReader : IRatesReader
    {
        public DailyRates Read(string path)
        {
            RateFile file;
            try
            {
                string json = File.ReadAllText(path);
                file = new JavaScriptSerializer().Deserialize<RateFile>(json);
            }
            catch (Exception ex)
            {
                throw new FormatException("تعذرت قراءة الملف أو أن صيغة JSON غير صحيحة", ex);
            }

            if (file == null || file.Rates == null)
                throw new FormatException("الملف لا يحتوي على أسعار");

            DateTime date;
            if (!DateTime.TryParseExact(file.Date, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                                        DateTimeStyles.None, out date))
                throw new FormatException("التاريخ غير صحيح");

            if (file.Base != "USD" || !file.Rates.ContainsKey("USD") || file.Rates["USD"] != 1)
                throw new FormatException("يجب أن يكون الدولار هو العملة المرجعية وسعره 1");

            foreach (KeyValuePair<string, decimal> rate in file.Rates)
            {
                if (rate.Value <= 0)
                    throw new FormatException("سعر العملة " + rate.Key + " يجب أن يكون موجباً");
            }

            return new DailyRates(date, file.Rates);
        }
    }
}

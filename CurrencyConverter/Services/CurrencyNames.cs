using System.Collections.Generic;

namespace CurrencyConverter
{
    // الاسم العربي لكل رمز عملة
    public static class CurrencyNames
    {
        private static Dictionary<string, string> names = new Dictionary<string, string>
        {
            { "USD", "دولار أمريكي" },
            { "ILS", "شيكل" },
            { "JOD", "دينار أردني" },
            { "EGP", "جنيه مصري" },
            { "SAR", "ريال سعودي" },
            { "AED", "درهم إماراتي" },
            { "KWD", "دينار كويتي" },
            { "QAR", "ريال قطري" },
            { "BHD", "دينار بحريني" },
            { "OMR", "ريال عماني" },
            { "TRY", "ليرة تركية" }
        };

        public static string Get(string code)
        {
            return names.ContainsKey(code) ? names[code] : code;
        }
    }
}

using System.Collections.Generic;

namespace CurrencyConverter
{
    // يطابق شكل ملف JSON كما هو: date و base و rates
    public class RateFile
    {
        public string Date { get; set; }
        public string Base { get; set; }
        public Dictionary<string, decimal> Rates { get; set; }
    }
}

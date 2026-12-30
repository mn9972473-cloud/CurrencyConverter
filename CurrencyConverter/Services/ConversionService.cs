namespace CurrencyConverter
{
    // منطق التحويل منفصل عن أزرار الشاشة
    public class ConversionService
    {
        // سعر وحدة واحدة من العملة المصدر
        public decimal GetRate(DailyRates day, string from, string to)
        {
            return day.Rates[to] / day.Rates[from];
        }

        // الناتج = المبلغ × (سعر الهدف ÷ سعر المصدر)
        public decimal Convert(DailyRates day, string from, string to, decimal amount)
        {
            return amount * GetRate(day, from, to);
        }
    }
}

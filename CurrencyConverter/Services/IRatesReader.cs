namespace CurrencyConverter
{
    // واجهة برمجية (Interface): أي قارئ أسعار يجب أن يوفر الدالة Read
    public interface IRatesReader
    {
        DailyRates Read(string path);
    }
}

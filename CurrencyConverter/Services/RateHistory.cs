using System.Collections.Generic;

namespace CurrencyConverter
{
    // نقاط الرسم البياني وإحصاءاتها
    public class RateHistory
    {
        public List<RatePoint> Points { get; private set; }
        public decimal Lowest { get; private set; }
        public decimal Highest { get; private set; }
        public decimal Average { get; private set; }

        public RateHistory(List<RatePoint> points)
        {
            Points = points;
            if (points.Count == 0)
                return;

            Lowest = points[0].Rate;
            Highest = points[0].Rate;
            decimal sum = 0;

            foreach (RatePoint point in points)
            {
                if (point.Rate < Lowest)
                    Lowest = point.Rate;
                if (point.Rate > Highest)
                    Highest = point.Rate;
                sum += point.Rate;
            }

            Average = sum / points.Count;
        }
    }
}
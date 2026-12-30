using System;
using System.Collections.Generic;

namespace CurrencyConverter
{
    // الأزواج المفضلة داخل الذاكرة فقط: Item1 = من عملة، Item2 = إلى عملة
    public class FavoritesService
    {
        private List<Tuple<string, string>> pairs = new List<Tuple<string, string>>();

        // ترجع false إذا كان الزوج موجوداً من قبل
        public bool Add(string from, string to)
        {
            Tuple<string, string> pair = Tuple.Create(from, to);
            if (pairs.Contains(pair))
                return false;

            pairs.Add(pair);
            return true;
        }

        public void Remove(Tuple<string, string> pair)
        {
            pairs.Remove(pair);
        }

        // ترجع نسخة حتى لا تتغير القائمة الأصلية من الخارج
        public List<Tuple<string, string>> GetAll()
        {
            return new List<Tuple<string, string>>(pairs);
        }

        public void Clear()
        {
            pairs.Clear();
        }
    }
}

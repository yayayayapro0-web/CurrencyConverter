using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConverter.Services
{
    public class SessionService
    {
        private List<Tuple<string, string>> favorites = new List<Tuple<string, string>>();

        public List<Tuple<string, string>> GetFavorites()
        {
            return new List<Tuple<string, string>>(favorites);
        }

        public string AddFavorite(string fromCode, string toCode)
        {
            if (string.IsNullOrEmpty(fromCode) || string.IsNullOrEmpty(toCode))
                return "الرجاء اختيار العملتين";

            Tuple<string, string> pair = new Tuple<string, string>(fromCode, toCode);

            if (favorites.Contains(pair))
                return "هذا الزوج موجود في المفضلة مسبقاً";

            favorites.Add(pair);
            return "تمت إضافة " + fromCode + " إلى " + toCode + " للمفضلة";
        }

        public void RemoveFavorite(string fromCode, string toCode)
        {
            favorites.Remove(new Tuple<string, string>(fromCode, toCode));
        }

        public void Clear()
        {
            favorites.Clear();
        }
    }
}
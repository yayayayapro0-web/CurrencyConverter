using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using CurrencyConverter.Models;

namespace CurrencyConverter.Services
{
    public class JsonRateRepository : IRateRepository
    {
        private SortedList<DateTime, ExchangeRateDay> archive = new SortedList<DateTime, ExchangeRateDay>();
        private Dictionary<string, string> names = new Dictionary<string, string>();

        public JsonRateRepository()
        {
            names.Add("USD", "دولار أمريكي");
            names.Add("ILS", "شيكل");
            names.Add("JOD", "دينار أردني");
            names.Add("EGP", "جنيه مصري");
            names.Add("SAR", "ريال سعودي");
            names.Add("AED", "درهم إماراتي");
            names.Add("KWD", "دينار كويتي");
            names.Add("QAR", "ريال قطري");
            names.Add("BHD", "دينار بحريني");
            names.Add("OMR", "ريال عماني");
            names.Add("TRY", "ليرة تركية");
        }

        public string LoadFolder(string folder)
        {
            if (!Directory.Exists(folder))
                return "مجلد البيانات غير موجود: " + folder;

            string[] files = Directory.GetFiles(folder, "*.json");
            string errors = string.Empty;

            foreach (string file in files)
            {
                string message = LoadFile(file);
                if (!string.IsNullOrEmpty(message))
                    errors += message + Environment.NewLine;
            }

            return errors;
        }

        public string LoadFile(string path)
        {
            string fileName = Path.GetFileName(path);

            try
            {
                string text = File.ReadAllText(path);
                JavaScriptSerializer serializer = new JavaScriptSerializer();
                ExchangeRateDay day = serializer.Deserialize<ExchangeRateDay>(text);

                if (day == null || day.Rates == null || day.Rates.Count == 0)
                    return "الملف لا يحتوي على أسعار: " + fileName;

                DateTime date;
                if (!DateTime.TryParseExact(day.Date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
                    return "تاريخ غير صحيح في الملف: " + fileName;

                if (day.Base != "USD")
                    return "العملة المرجعية يجب أن تكون USD في الملف: " + fileName;

                if (!day.Rates.ContainsKey("USD") || day.Rates["USD"] != 1)
                    return "سعر الدولار يجب أن يكون 1 في الملف: " + fileName;

                foreach (decimal rate in day.Rates.Values)
                {
                    if (rate <= 0)
                        return "يوجد سعر غير موجب في الملف: " + fileName;
                }

                archive[date] = day;
                return string.Empty;
            }
            catch (Exception)
            {
                return "فشل قراءة الملف: " + fileName;
            }
        }

        public List<DateTime> GetDates()
        {
            return new List<DateTime>(archive.Keys);
        }

        public List<CurrencyRate> GetRates(DateTime date)
        {
            List<CurrencyRate> rates = new List<CurrencyRate>();

            if (!archive.ContainsKey(date))
                return rates;

            foreach (KeyValuePair<string, decimal> item in archive[date].Rates)
            {
                string name = item.Key;
                if (names.ContainsKey(item.Key))
                    name = names[item.Key];

                rates.Add(new CurrencyRate(item.Key, name, item.Value));
            }

            return rates;
        }

        public ExchangeRateDay GetLatestDay()
        {
            if (archive.Count == 0)
                return null;

            return archive.Values[archive.Count - 1];
        }
        public List<TrendPoint> GetTrend(string code, DateTime start, DateTime end)
        {
            List<TrendPoint> points = new List<TrendPoint>();

            foreach (KeyValuePair<DateTime, ExchangeRateDay> item in archive)
            {
                if (item.Key >= start.Date && item.Key <= end.Date && item.Value.Rates.ContainsKey(code))
                    points.Add(new TrendPoint(item.Key, item.Value.Rates[code]));
            }

            return points;
        }
    }
}
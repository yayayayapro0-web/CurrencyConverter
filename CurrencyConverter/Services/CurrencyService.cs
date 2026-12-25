using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CurrencyConverter.Models;

namespace CurrencyConverter.Services
{
    public class CurrencyService
    {
        public decimal Convert(ExchangeRateDay day, string fromCode, string toCode, decimal amount)
        {
            if (day == null)
                throw new ArgumentException("لا توجد أسعار متاحة");

            if (amount < 0)
                throw new ArgumentException("المبلغ يجب ألا يكون سالباً");

            if (!day.Rates.ContainsKey(fromCode) || !day.Rates.ContainsKey(toCode))
                throw new ArgumentException("العملة غير موجودة في ملف الأسعار");

            decimal fromRate = day.Rates[fromCode];
            decimal toRate = day.Rates[toCode];

            return amount * (toRate / fromRate);
        }

        public decimal GetUnitRate(ExchangeRateDay day, string fromCode, string toCode)
        {
            return Convert(day, fromCode, toCode, 1);
        }
    }
}
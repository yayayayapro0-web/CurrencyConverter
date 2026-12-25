using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CurrencyConverter.Models;

namespace CurrencyConverter.Services
{
    public interface IRateRepository
    {
        string LoadFolder(string folder);
        string LoadFile(string path);
        List<DateTime> GetDates();
        List<CurrencyRate> GetRates(DateTime date);
        ExchangeRateDay GetLatestDay();
        List<TrendPoint> GetTrend(string code, DateTime start, DateTime end);

    }
}
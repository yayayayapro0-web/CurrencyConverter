using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConverter.Models
{
    public class TrendPoint
    {
        public DateTime Date { get; set; }
        public decimal Rate { get; set; }

        public TrendPoint(DateTime date, decimal rate)
        {
            Date = date;
            Rate = rate;
        }
    }
}
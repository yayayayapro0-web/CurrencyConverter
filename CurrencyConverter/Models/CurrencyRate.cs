using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConverter.Models
{
    public class CurrencyRate
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public decimal Rate { get; set; }

        public CurrencyRate(string code, string name, decimal rate)
        {
            Code = code;
            Name = name;
            Rate = rate;
        }
    }
}
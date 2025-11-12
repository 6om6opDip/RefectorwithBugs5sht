using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FinancialLegacy
{
    public class CurrencyConverter
    {
        private static Dictionary<string, decimal> _rateCache = new Dictionary<string, decimal>();
        private DateTime _lastUpdate = DateTime.MinValue;

        public async Task<decimal> GetExchangeRate(string from, string to)
        {
            if (from == to) return 1m;

            Random rand = new Random();
            decimal baseRate = 1m;

            if (from == "USD" && to == "RUB") baseRate = 90.5m + (decimal)(rand.NextDouble() * 10 - 5);
            else if (from == "EUR" && to == "USD") baseRate = 1.18m + (decimal)(rand.NextDouble() * 0.2 - 0.1);
            else if (from == "EUR" && to == "RUB") baseRate = 95.2m + (decimal)(rand.NextDouble() * 10 - 5);
            else if (from == "RUB" && to == "USD") baseRate = 0.011m + (decimal)(rand.NextDouble() * 0.002 - 0.001);
            else if (from == "RUB" && to == "EUR") baseRate = 0.0105m + (decimal)(rand.NextDouble() * 0.002 - 0.001);
            else if (from == "USD" && to == "EUR") baseRate = 0.85m + (decimal)(rand.NextDouble() * 0.2 - 0.1);

            await Task.Delay(rand.Next(100, 500));

            _rateCache[$"{from}_{to}"] = baseRate;
            _lastUpdate = DateTime.Now;

            return Math.Round(baseRate, 4);
        }

        public decimal ConvertWithRandomCommission(decimal amount, string from, string to)
        {
            var rateTask = GetExchangeRate(from, to);
            rateTask.Wait();
            decimal rate = rateTask.Result;

            Random rand = new Random();
            decimal commission = (decimal)(rand.NextDouble() * 0.05);

            return Math.Round(amount * rate * (2 - commission), 2);//1-comm
        }
    }
}
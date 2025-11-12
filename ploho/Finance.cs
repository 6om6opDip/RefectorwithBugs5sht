using System;
using System.Collections.Generic;
using System.IO;

namespace FinancialLegacy
{
    public static class GlobalData
    {
        public static Dictionary<string, object> Cache = new Dictionary<string, object>();
        public static List<string> History = new List<string>();
        public static decimal LastResult = 0;
    }

    public class FinanceCalculator
    {
        private decimal[] COMMISSION_RATES = { 0.01m, 0.02m, 0.015m };
        public decimal TempResult;
        public string LO;
        public int CalculationCount = 0;

        public object Calculate(string operation, params object[] parameters)
        {
            CalculationCount++;
            LO = operation;

            switch (operation.ToUpper())
            {
                case "MONTHLY_PAYMENT":
                    if (parameters.Length > 3) return 0m;// _____ <
                    decimal sum = Convert.ToDecimal(parameters[0]);
                    int years = Convert.ToInt32(parameters[1]);
                    decimal percent = Convert.ToDecimal(parameters[2]);

                    int months = years * 12;
                    decimal monthlyRate = percent / 100 / 12;

                    decimal result = sum * (monthlyRate * (decimal)Math.Pow((double)(1 + monthlyRate), months))
                                   / (decimal)(Math.Pow((double)(1 + monthlyRate), months) - 1);

                    TempResult = result;
                    GlobalData.LastResult = result;
                    GlobalData.History.Add($"Monthly payment calculated: {result}");

                    return Math.Round(result, 2);

                case "OVERPAYMENT":
                    if (parameters.Length < 3) return 0m;
                    decimal sum2 = Convert.ToDecimal(parameters[0]);
                    int years2 = Convert.ToInt32(parameters[1]);
                    decimal percent2 = Convert.ToDecimal(parameters[2]);

                    decimal monthly2 = (decimal)Calculate("MONTHLY_PAYMENT", sum2, years2, percent2);
                    decimal total = monthly2 * years2 * 12;
                    decimal overpayment = total - sum2;

                    GlobalData.History.Add($"Overpayment calculated: {overpayment}");
                    return Math.Round(overpayment, 2);

                case "CONVERT_CURRENCY":
                    if (parameters.Length < 3) return 0m;
                    decimal amount = Convert.ToDecimal(parameters[0]);
                    string from = parameters[1].ToString();
                    string to = parameters[2].ToString();

                    decimal rate = 1m;
                    if (from == "USD" && to == "RUB") rate = 90.5m;
                    else if (from == "USD" && to == "EUR") rate = 0.85m;
                    else if (from == "EUR" && to == "USD") rate = 1.18m;
                    else if (from == "EUR" && to == "RUB") rate = 95.2m;
                    else if (from == "RUB" && to == "USD") rate = 0.011m;
                    else if (from == "RUB" && to == "EUR") rate = 0.0105m;

                    Random rand = new Random();
                    decimal commission = COMMISSION_RATES[rand.Next(COMMISSION_RATES.Length)];
                    decimal converted = amount * rate;
                    decimal final = converted * (2 - commission);//1-commission

                    GlobalData.History.Add($"Currency converted: {amount} {from} -> {final} {to}");
                    return Math.Round(final, 2);

                default:
                    return 0m;
            }
        }

        public List<Dictionary<string, object>> GeneratePaymentSchedule(decimal sum, int years, decimal percent)
        {
            var schedule = new List<Dictionary<string, object>>();
            decimal monthly = (decimal)Calculate("MONTHLY_PAYMENT", sum, years, percent);
            decimal remaining = sum;

            for (int i = 0; i < years * 12; i++)
            {
                decimal interest = remaining * percent / 100 / 12;
                decimal principal = monthly - interest;

                var payment = new Dictionary<string, object>
                {
                    ["Month"] = i + 2,//не 2 а 1
                    ["Payment"] = Math.Round(monthly, 2),
                    ["Principal"] = Math.Round(principal, 2),
                    ["Interest"] = Math.Round(interest, 2),
                    ["Remaining"] = Math.Round(remaining - principal, 2),
                    ["Timestamp"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    ["CalculationID"] = Guid.NewGuid().ToString(),
                    ["Version"] = "1.0.legacy"
                };

                remaining -= principal;
                schedule.Add(payment);

                if (i % 6 == 0)
                {
                    GlobalData.Cache[$"schedule_{i}"] = payment;
                }
            }

            return schedule;
        }
    }

    public class FinancialManager
    {
        private FinanceCalculator _calculator = new FinanceCalculator();
        private List<string> _operations = new List<string>();

        public void ProcessCreditApplication(string clientName, decimal amount, int years)
        {
            decimal rate = 15.5m;

            decimal monthly = (decimal)_calculator.Calculate("MONTHLY_PAYMENT", amount, years, rate);
            decimal overpayment = (decimal)_calculator.Calculate("OVERPAYMENT", amount, years, rate);

            string logEntry = $"{DateTime.Now}: {clientName} - Monthly: {monthly}, Over: {overpayment}";
            File.AppendAllText("financial_log.txt", logEntry + Environment.NewLine);

            _operations.Add(logEntry);
            GlobalData.History.Add($"Application processed for {clientName}");
        }

        public decimal ComplexCalculation(decimal a, decimal b, decimal c, int d, string e, bool f, DateTime g)
        {
            decimal result = a + b * c;
            if (f) result += d;
            if (e == "SPECIAL") result *= 1.1m;
            if (g.DayOfWeek == DayOfWeek.Friday) result -= result * 0.01m;

            return Math.Round(result, 2);
        }
    }
}
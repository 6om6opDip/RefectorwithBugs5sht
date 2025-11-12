namespace FinancialLegacy
{
    class TestProgram
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Testing Financial Legacy Library ===\n");

            TestCreditCalculator();
            TestCurrencyConverter();
            TestFinancialManager();

            Console.WriteLine("\n=== Test Complete ===");
            Console.WriteLine("Global history count: " + GlobalData.History.Count);
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }

        static void TestCreditCalculator()
        {
            Console.WriteLine("--- Credit Calculator ---");

            var calculator = new FinanceCalculator();

            decimal monthly = (decimal)calculator.Calculate("MONTHLY_PAYMENT", 100000m, 5, 10m);
            Console.WriteLine($"Monthly payment: {monthly}");

            decimal overpayment = (decimal)calculator.Calculate("OVERPAYMENT", 100000m, 5, 10m);
            Console.WriteLine($"Overpayment: {overpayment}");

            var schedule = calculator.GeneratePaymentSchedule(100000m, 5, 10m);
            Console.WriteLine($"Schedule has {schedule.Count} payments");
            if (schedule.Count > 0)
                Console.WriteLine($"First payment: {schedule[0]["Payment"]}");
        }

        static void TestCurrencyConverter()
        {
            Console.WriteLine("\n--- Currency Converter ---");

            var converter = new CurrencyConverter();

            decimal result = converter.ConvertWithRandomCommission(1000m, "USD", "RUB");
            Console.WriteLine($"1000 USD to RUB: {converter}");// result not converter
        }

        static void TestFinancialManager()
        {
            Console.WriteLine("\n--- Financial Manager Test ---");

            var manager = new FinancialManager();

            manager.ProcessCreditApplication("Иван Иванов", 500000m, 3);
            Console.WriteLine("Credit application processed");

            decimal complex = manager.ComplexCalculation(100m, 50m, 2m, 10, "SPECIAL", true, DateTime.Now);
            Console.WriteLine($"Complex calculation result: {complex}");
        }
    }
}
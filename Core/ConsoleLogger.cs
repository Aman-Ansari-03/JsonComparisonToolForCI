using JsonComparisonToolForCI.Interfaces;

namespace JsonComparisonToolForCI.Core
{
    public class ConsoleLogger : ILogger
    {
        public void Log(string message)
        {
            Console.WriteLine(message);
        }

        public void LogHeader(string header)
        {
            Console.WriteLine(new string('=', 40));
            Console.WriteLine(header.ToUpper());
            Console.WriteLine(new string('=', 40));
        }

        public void LogDifference((DateTime Date, double ProductionCount, double TestCount, double Difference) difference)
        {
            Console.WriteLine($"Date: {difference.Date:yyyy-MM-dd}");
            Console.WriteLine($"Production Count: {difference.ProductionCount}");
            Console.WriteLine($"Test Count: {difference.TestCount}");
            Console.WriteLine($"Absolute Difference: {difference.Difference}");
            Console.WriteLine("---");
        }

        public void LogWarning(string message)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"WARNING: {message}");
            Console.ResetColor();
        }

        public void LogError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"ERROR: {message}");
            Console.ResetColor();
        }
    }
}

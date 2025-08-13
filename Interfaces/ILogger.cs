namespace JsonComparisonToolForCI.Interfaces
{
    /// <summary>
    /// Interface for logging operations in the JSON comparison tool
    /// </summary>
    public interface ILogger
    {
        /// <summary>
        /// Log a standard message
        /// </summary>
        /// <param name="message">Message to log</param>
        void Log(string message);

        /// <summary>
        /// Log a header/section title
        /// </summary>
        /// <param name="header">Header text</param>
        void LogHeader(string header);

        /// <summary>
        /// Log a difference between production and test data
        /// </summary>
        /// <param name="difference">Difference details</param>
        void LogDifference((DateTime Date, double ProductionCount, double TestCount, double Difference) difference);

        /// <summary>
        /// Log a warning message
        /// </summary>
        /// <param name="message">Warning message</param>
        void LogWarning(string message);

        /// <summary>
        /// Log an error message
        /// </summary>
        /// <param name="message">Error message</param>
        void LogError(string message);
    }
}

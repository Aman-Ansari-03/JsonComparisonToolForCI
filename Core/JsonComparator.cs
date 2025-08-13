using JsonComparisonToolForCI.Interfaces;
using JsonComparisonToolForCI.Model;
using Newtonsoft.Json.Linq;

namespace JsonComparisonToolForCI.Core
{
    public class JsonComparator
    {
        private readonly ILogger _logger;

        // Constructor to inject logger
        public JsonComparator(ILogger logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public List<(DateTime Date, double ProductionCount, double TestCount, double Difference)> CompareTransformedJsonContents(string productionJsonContent, string testJsonContent)
        {
            //// Validate input file paths
            //ValidateFilePath(productionFilePath, "Production");
            //ValidateFilePath(testFilePath, "Test");

            var productionData = ParseTransformedJsonContent(productionJsonContent, "Production");
            var testData = ParseTransformedJsonContent(testJsonContent, "Test");

            //// Read and parse production data
            //var productionData = ParseJsonFile(productionFilePath, "Production");

            //// Read and parse test data
            //var testData = ParseJsonFile(testFilePath, "Test");

            // Compare the datasets
            var differences = new List<(DateTime Date, double ProductionCount, double TestCount, double Difference)>();

            // Get all unique dates from both datasets
            var allDates = productionData.Select(p => p.Date)
                .Union(testData.Select(t => t.Date))
                .OrderBy(d => d);

            foreach (var date in allDates)
            {
                var productionRecord = productionData.FirstOrDefault(p => p.Date == date);
                var testRecord = testData.FirstOrDefault(t => t.Date == date);

                // Check for missing records
                if (productionRecord == null)
                {
                    _logger.LogWarning($"Production data missing for {date:yyyy-MM-dd}");
                    continue;
                }

                if (testRecord == null)
                {
                    _logger.LogWarning($"Test data missing for {date:yyyy-MM-dd}");
                    continue;
                }

                // Compare counts with a small tolerance for floating-point comparisons
                const double TOLERANCE = 0.001;
                if (Math.Abs(productionRecord.Count - testRecord.Count) > TOLERANCE)
                {
                    differences.Add((
                        date,
                        productionRecord.Count,
                        testRecord.Count,
                        Math.Abs(productionRecord.Count - testRecord.Count)
                    ));
                }
            }

            return differences;
        }

        private void ValidateFilePath(string filePath, string fileType)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException($"{fileType} file path cannot be empty.");
            }

            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"{fileType} file not found: {filePath}");
            }
        }

        private List<DataRecord> ParseJsonFile(string filePath, string fileType)
        {
            try
            {
                // Read file content
                string jsonContent = File.ReadAllText(filePath);

                // Parse JSON array
                var records = new List<DataRecord>();

                // Use JArray to parse the MongoDB-style JSON
                var jsonArray = JArray.Parse("[" + jsonContent.Replace("}{", "},{") + "]");

                foreach (var item in jsonArray)
                {
                    // Extract date and count
                    DateTime date = item["_id"]["$date"].ToObject<DateTime>();
                    double count = item["count"].ToObject<double>();

                    records.Add(new DataRecord
                    {
                        Date = date.Date,
                        Count = count
                    });
                }

                _logger.Log($"{fileType} file parsed successfully. Records found: {records.Count}");
                return records;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error parsing {fileType} file: {ex.Message}");
                throw;
            }
        }

        private List<DataRecord> ParseTransformedJsonContent(string jsonContent, string fileType)
        {
            try
            {
                // Parse standard JSON array
                var jsonArray = JArray.Parse(jsonContent);

                var records = new List<DataRecord>();

                foreach (var item in jsonArray)
                {
                    // Parse date and count from standard JSON
                    DateTime date = DateTime.Parse(item["_id"].ToString());
                    double count = (double)item["count"];

                    records.Add(new DataRecord
                    {
                        Date = date.Date,
                        Count = count
                    });
                }

                return records;
            }
            catch (Exception ex)
            {
                // Log parsing error
                throw new Exception($"Error parsing {fileType} JSON: {ex.Message}", ex);
            }
        }
    }
}

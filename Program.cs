using JsonComparisonToolForCI;
using JsonComparisonToolForCI.Core;
using JsonComparisonToolForCI.Interfaces;

public class Program
{
    public static void Main(string[] args)
    {
        try
        {
            string currentDirectory = AppDomain.CurrentDomain.BaseDirectory;

            // Remove bin/Debug path segments
            string projectRoot = currentDirectory;
            while (projectRoot.Contains("bin") || projectRoot.Contains("Debug"))
            {
                projectRoot = Directory.GetParent(projectRoot).FullName;
            }

            string productionFilePath = Path.Combine(projectRoot, "CompareFile", "Production.json");
            string testFilePath = Path.Combine(projectRoot, "CompareFile", "Test.json");

            // Read the raw MongoDB export
            string productionRawData = File.ReadAllText(productionFilePath);
            string testRawData = File.ReadAllText(testFilePath);

            // Transform to valid JSON
            string productionJsonContent = JsonTransformer.ConvertMongoShellOutputToJson(productionRawData);
            string testJsonContent = JsonTransformer.ConvertMongoShellOutputToJson(testRawData);

            // Create logger
            ILogger logger = new ConsoleLogger();

            // Create comparator with logger
            var comparator = new JsonComparator(logger);

            // Compare files 
            var differences = comparator.CompareTransformedJsonContents(productionJsonContent, testJsonContent);

            // Display results
            logger.LogHeader("JSON Comparison Results");

            if (differences.Count == 0)
            {
                logger.Log("No differences found between production and test data.");
            }
            else
            {
                logger.Log($"Found {differences.Count} difference(s):");
                foreach (var diff in differences)
                {
                    logger.LogDifference(diff);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred: {ex.Message}");
            Console.WriteLine(ex.StackTrace);
        }
    }
}
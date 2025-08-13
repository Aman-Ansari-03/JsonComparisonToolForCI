
namespace JsonComparisonToolForCI.Core
{
    public class JsonTransformer
    {
        public static string ConvertMongoShellOutputToJson(string mongoShellOutput)
        {
            try
            {
                // Prepare the input by removing any extra whitespace and newlines
                mongoShellOutput = System.Text.RegularExpressions.Regex.Replace(
                    mongoShellOutput,
                    @"\s+",
                    " "
                );

                // Create a list to store processed documents
                var processedDocuments = new List<string>();

                // Regex to match complete MongoDB document blocks
                var documentPattern = @"\{\s*""_id""\s*:\s*ISODate\(""[^""]+""?\)\s*,\s*""count""\s*:\s*\d+\.\d+\s*\}";
                var documents = System.Text.RegularExpressions.Regex.Matches(mongoShellOutput, documentPattern);

                foreach (System.Text.RegularExpressions.Match docMatch in documents)
                {
                    string doc = docMatch.Value;

                    // Replace ISODate with a standard JSON date format
                    doc = System.Text.RegularExpressions.Regex.Replace(
                        doc,
                        @"ISODate\(""([^""]+)""\)",
                        m => $"\"{m.Groups[1].Value}\""
                    );

                    // Ensure proper JSON formatting
                    doc = doc.Replace("ObjectId(", "\"")
                             .Replace(")", "\"");

                    processedDocuments.Add(doc);
                }

                // Wrap in a JSON array
                return $"[{string.Join(",", processedDocuments)}]";
            }
            catch (Exception ex)
            {
                // Log or handle the error appropriately
                throw new Exception($"Error converting MongoDB shell output to JSON: {ex.Message}", ex);
            }
        }
    }

}

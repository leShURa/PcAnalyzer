using System.Text.Json;

namespace ExportJson;

/// <summary>
/// Provides utility methods to export system information to JSON files.
/// </summary>
public class FileExportJson
{
    /// <summary>
    /// Creates a JSON file containing the provided data and saves it to the appropriate directory.
    /// </summary>
    /// <param name="name">The name identifier for the computer or device.</param>
    /// <param name="save">The list of data strings to be serialized.</param>
    /// <param name="type">The category of data (e.g., "CPU", "GPU"), used to structure the folder hierarchy.</param>
    /// <param name="appendOrNot">A flag indicating whether to append to an existing file ("Yes") or overwrite it ("No").</param>
    public static void CreateAndExportJson(string name, List<string> save, string type, string appendOrNot)
    {
        try
        {
            // Define the directory structure: JsonSaveFiles / [Type]
            string folder = Path.Combine("JsonSaveFiles", type);
            Directory.CreateDirectory(folder);

            string path = Path.Combine(folder, $"{name}__{type}.json");

            // Configure JSON serialization with indentation for readability
            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string json = JsonSerializer.Serialize(save, options);

            // Handle Append vs. Overwrite behavior
            if (appendOrNot == "Yes")
            {
                File.AppendAllText(path, json);
                Console.WriteLine($"Append export successful: {path}");
            }
            else
            {
                File.WriteAllText(path, json);
                Console.WriteLine($"Overwrite export successful: {path}");
            }
        }
        catch (Exception ex)
        {
            // Log any errors during the file operations
            Console.WriteLine($"Error exporting to JSON: {ex.Message}");
            Console.ReadLine();
        }
    }
}

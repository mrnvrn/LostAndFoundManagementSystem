using System.Text.Json;

namespace LostAndFoundData
{
    internal class StudentJsonDataService
    {
        private readonly string _jsonFileName = Path.Combine(AppContext.BaseDirectory, "Student.json");

        public void SaveDataToJsonFile(List<string> studentNumbers)
        {
            string json = JsonSerializer.Serialize(studentNumbers, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_jsonFileName, json);
        }

        public List<string> RetrieveDataFromJsonFile()
        {
            if (!File.Exists(_jsonFileName))
            {
                return new List<string>();
            }

            string json = File.ReadAllText(_jsonFileName);
            return JsonSerializer.Deserialize<List<string>>(json) ?? new List<string>();
        }
    }
}

using System.Text.Json;

namespace LostAndFoundData
{
    internal class AdminJsonDataService
    {
        private readonly string _jsonFileName = Path.Combine(AppContext.BaseDirectory, "Admin.json");

        public void SaveDataToJsonFile(List<Admin> admins)
        {
            string json = JsonSerializer.Serialize(admins, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_jsonFileName, json);
        }

        public List<Admin> RetrieveDataFromJsonFile()
        {
            if (!File.Exists(_jsonFileName))
            {
                return new List<Admin>();
            }

            string json = File.ReadAllText(_jsonFileName);
            return JsonSerializer.Deserialize<List<Admin>>(json) ?? new List<Admin>();
        }
    }
}

using System.Text.Json;

namespace LostAndFoundData
{
    internal class ItemJsonDataService
    {
        private readonly string _jsonFileName = Path.Combine(AppContext.BaseDirectory, "Item.json");

        public void SaveDataToJsonFile(List<Item> items)
        {
            string json = JsonSerializer.Serialize(items, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_jsonFileName, json);
        }

        public List<Item> RetrieveDataFromJsonFile()
        {
            if (!File.Exists(_jsonFileName))
            {
                return new List<Item>();
            }

            string json = File.ReadAllText(_jsonFileName);
            return JsonSerializer.Deserialize<List<Item>>(json) ?? new List<Item>();
        }
    }
}

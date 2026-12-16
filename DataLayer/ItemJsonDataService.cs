using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace LostAndFoundData
{
    public class ItemJsonDataService
    {
        private List<Item> items = new List<Item>();
        private readonly string _jsonItemFileName;

        public ItemJsonDataService()
        {
            _jsonItemFileName = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, "Item.json");

            RetrieveDataFromJsonFile();
        }

        private void SaveDataToJsonFile()
        {
            string json = JsonSerializer.Serialize(
                items, new JsonSerializerOptions { WriteIndented = true });

            File.WriteAllText(_jsonItemFileName, json);
        }

        private void RetrieveDataFromJsonFile()
        {
            if (!File.Exists(_jsonItemFileName))
                return;

            items = JsonSerializer.Deserialize<List<Item>>(
                File.ReadAllText(_jsonItemFileName)) ?? new List<Item>();
        }

        public Item GetItem(string claimNumber)
        {
            return items.FirstOrDefault(i => string.Equals(
                i.ClaimNumber, claimNumber?.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        public bool AddItem(Item item)
        {
            if (item == null || string.IsNullOrWhiteSpace(item.ClaimNumber))
                return false;

            if (GetItem(item.ClaimNumber) != null)
                return false;

            item.ClaimNumber = item.ClaimNumber.Trim();
            items.Add(item);
            SaveDataToJsonFile();
            return true;
        }
    }
}
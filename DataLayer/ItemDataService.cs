namespace LostAndFoundData
{
    public class ItemDataService
    {
        private readonly ItemJsonDataService _jsonService = new ItemJsonDataService();
        private List<Item> items = new List<Item>();

        public ItemDataService()
        {
            items = _jsonService.RetrieveDataFromJsonFile();

            if (items.Count == 0)
            {
                PopulateDummyItems();
                _jsonService.SaveDataToJsonFile(items);
            }
        }

        // Mga "lost item reports" ng students (may claim number na, hindi pa nahahanap)
        private void PopulateDummyItems()
        {
            items.Add(new Item() { ClaimNumber = "2024", StudentNumber = "2011-00066-BN-0" });
            items.Add(new Item() { ClaimNumber = "2025", StudentNumber = "2012-00066-BN-0" });
            items.Add(new Item() { ClaimNumber = "2026", StudentNumber = "2013-00066-BN-0" });
        }

        public List<Item> RetrieveAllItems()
        {
            return items;
        }

        public Item? GetItemByClaimNumber(string claimNumber)
        {
            foreach (Item item in items)
            {
                if (item.ClaimNumber.Equals(claimNumber.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    return item;
                }
            }

            return null;
        }

        public bool IsClaimNumberExists(string claimNumber)
        {
            return GetItemByClaimNumber(claimNumber) != null;
        }

        public void SaveChanges()
        {
            _jsonService.SaveDataToJsonFile(items);
        }
    }
}

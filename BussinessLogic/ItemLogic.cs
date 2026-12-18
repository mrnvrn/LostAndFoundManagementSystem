using LostAndFoundData;

namespace LostAndFoundBusinessLogic
{
    public class ItemLogic
    {
        private ItemDBDataService dataService = new ItemDBDataService();

        public string GetNextClaimNumber()
        {
            return dataService.GenerateClaimNumber();
        }

        public bool RecordFoundItem(string claimNumber, string itemName, string category,
                                    string locationFound, DateTime dateFound, string description)
        {
            if (string.IsNullOrWhiteSpace(claimNumber) ||
                string.IsNullOrWhiteSpace(itemName) ||
                string.IsNullOrWhiteSpace(locationFound) ||
                string.IsNullOrWhiteSpace(description))
                return false;

            Item item = new Item
            {
                ClaimNumber = claimNumber.Trim(),
                ItemName = itemName.Trim(),
                Category = string.IsNullOrWhiteSpace(category) ? "Others" : category,
                LocationFound = locationFound.Trim(),
                DateFound = dateFound,
                Description = description.Trim()
            };

            return dataService.AddItem(item);
        }

        public Item CheckItem(string claimNumber)
        {
            if (string.IsNullOrWhiteSpace(claimNumber))
                return null;

            return dataService.GetItem(claimNumber);
        }

        public List<Item> SearchItems(string keyword, string category, string status)
        {
            return dataService.SearchItems(keyword, category, status);
        }
    }
}
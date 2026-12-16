using LostAndFoundData;

namespace LostAndFoundBusinessLogic
{
    public class ItemLogic
    {
        private ItemDBDataService dataService = new ItemDBDataService();

        public bool RecordFoundItem(string claimNumber, string description)
        {
            if (string.IsNullOrWhiteSpace(claimNumber) || string.IsNullOrWhiteSpace(description))
                return false;

            Item item = new Item
            {
                ClaimNumber = claimNumber.Trim(),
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
    }
}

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

        public string ClaimItem(string claimNumber, string claimantName, string claimantContact, bool ownershipVerified, string releasedBy)
        {
            if (string.IsNullOrWhiteSpace(claimNumber))
                return "Claim number is required. ";

              
            Item item = dataService.GetItem(claimNumber);

            if (item == null)
                return "Item not found.";

            if (item.Status == "Claimed")
                return "Item has already been claimed.";

            if (!ownershipVerified)
                return "Ownership verification failed. Please provide valid claimant information.";

           if (string.IsNullOrWhiteSpace(claimantName) || string.IsNullOrWhiteSpace(claimantContact))
                return "Claimant name and contact information are required.";

           bool done = dataService.ClaimItem(claimNumber, claimantName, claimantContact, releasedBy);

            return done ? "Item claimed successfully." : "Failed to claim the item.";

        }
    }
}
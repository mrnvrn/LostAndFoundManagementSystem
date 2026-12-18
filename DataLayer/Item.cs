namespace LostAndFoundData
{
    public class Item
    {
        public string ClaimNumber { get; set; }
        public string ItemName { get; set; }
        public string Category { get; set; }
        public string LocationFound { get; set; }
        public DateTime DateFound { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
        public string ClaimantName { get; set; }
        public string ClaimantContact { get; set; }
        public DateTime? DateClaimed { get; set; }
        public string ReleasedBy { get; set; }
        public bool OwnershipVerified { get; set; }
    }
}
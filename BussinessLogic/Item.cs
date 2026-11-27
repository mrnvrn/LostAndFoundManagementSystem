namespace LostAndFoundData
{
    public class Item
    {
        public string ClaimNumber { get; set; } = "";
        public string StudentNumber { get; set; } = "";
        public string Description { get; set; } = "";
        public short LockerNumber { get; set; }
        public bool IsFound { get; set; }
    }
}

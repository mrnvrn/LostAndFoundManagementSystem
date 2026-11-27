namespace LostAndFoundData
{
    public class AdminDataService
    {
        private readonly AdminJsonDataService _jsonService = new AdminJsonDataService();

        public List<Admin> AdminNumbers { get; set; } = new List<Admin>();

        public AdminDataService()
        {
            AdminNumbers = _jsonService.RetrieveDataFromJsonFile();

            if (AdminNumbers.Count == 0)
            {
                PopulateDummyAdminNumbers();
                _jsonService.SaveDataToJsonFile(AdminNumbers);
            }
        }

        private void PopulateDummyAdminNumbers()
        {
            AdminNumbers.Add(new Admin() { AdminID = "202611", AdminName = "Guard 1" });
            AdminNumbers.Add(new Admin() { AdminID = "202612", AdminName = "Guard 2" });
            AdminNumbers.Add(new Admin() { AdminID = "202613", AdminName = "Admin Office" });
        }

        public bool IsAdminNumberExists(string adminNumber)
        {
            foreach (Admin admin in AdminNumbers)
            {
                if (admin.AdminID.Equals(adminNumber.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }
    }
}

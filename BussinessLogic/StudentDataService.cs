namespace LostAndFoundData
{
    public class StudentDataService
    {
        private readonly StudentJsonDataService _jsonService = new StudentJsonDataService();
        private List<string> studentnumbers = new List<string>();

        public StudentDataService()
        {
            studentnumbers = _jsonService.RetrieveDataFromJsonFile();

            if (studentnumbers.Count == 0)
            {
                PopulateDummyStudentNumbers();
                _jsonService.SaveDataToJsonFile(studentnumbers);
            }
        }

        private void PopulateDummyStudentNumbers()
        {
            studentnumbers.Add("2011-00066-BN-0");
            studentnumbers.Add("2012-00066-BN-0");
            studentnumbers.Add("2013-00066-BN-0");
            studentnumbers.Add("2014-00066-BN-0");
            studentnumbers.Add("2015-00066-BN-0");
            studentnumbers.Add("2016-00066-BN-0");
        }

        public List<string> RetrieveAllStudentNumbers()
        {
            return studentnumbers;
        }

        public bool IsStudentNumberExists(string studentNumber)
        {
            foreach (string number in studentnumbers)
            {
                if (number.Equals(studentNumber.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }
    }
}

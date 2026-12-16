namespace LostAndFoundBussinessLogic
{
    public class AuthenticationLogic
    {
        private string adminNumber = "202611";

        public bool IsAdminNumberCorrect(string input)
        {
            return input != null && input.Trim() == adminNumber;
        }
    }
}

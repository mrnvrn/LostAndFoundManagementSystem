using LostAndFoundBusinessLogic;

namespace LostAndFoundManagementSystem
{

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to Lost and Found Management System");
            DisplayOptions;
            string userInput = Console.ReadLine();

            while (userInput != "x")
            {
                if (userInput == "1")
                {
                    ProcessAdminModule();
                }
                else if (userInput == "2")
                {
                    ProcessStudentModule();
                }
                else
                {
                    Console.WriteLine("Invalid input. Please try again.");
                }

                DisplayOptions();
                userInput = Console.ReadLine();
            }
        }

        static void DisplayOptions()
        {
            Console.WriteLine("Enter 1 - for admin/guard login");
            Console.WriteLine("Enter 2 - to check if your items was found");
            Console.WriteLine("Enter x - to exit");
            Console.Write("User input: ");
        }

        static void ProcessAdminModule()
        {
            AuthenticationLogic businessLogic = new AuthenticationLogic();

            Console.Write("Enter admin number: ");
            if (!businessLogic.IsAdminNumberCorrect(Console.ReadLine()))
            {
                Console.WriteLine("Wrong admin number");
                return;
            }

            Console.Write("Enter the claim number of the item found: ");
            string claimNumber = Console.ReadLine();

            Console.Write("Enter item description: ");
            string itemDescription = Console.ReadLine();

            if (itemLogicRecordFoundItem(claimNumber, itemDescription))
            {
                Console.WriteLine("Item recorded and marked as found");
            }
            else
            {
                Console.WriteLine("Claim Number is blank or already used");
            }
        }

            static void ProcessStudentModule()
            {
                Console.Write("Enter your claim number: ");
                Item item = itemLogic.FindItem(Console.ReadLine());

                if (item != null)
                {
                    Console.WriteLine($"Your item has been found. Description: {item.Description}");
                }
                else
                {
                    Console.WriteLine("No found item for that claim number");
                }
            }
        }
    }
                
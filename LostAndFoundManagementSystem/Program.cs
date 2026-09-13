namespace LostAndFoundManagementSystem
{

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Lost and Found Management System ==");
            Console.WriteLine("Enter 1 - for admin login");
            Console.WriteLine("Enter 2 - to check if your items was found");
            Console.WriteLine("Enter x - to exit");

            Console.WriteLine("User input:");
            string Admin = "202611";
            string checklogin = Console.ReadLine();

            string claimNumber = "2024";
            bool Itemfound = false;
            string itemDescription = "";

            while (checklogin != "x")
            {
                if (checklogin == "1")
                {
                    Console.Write("Enter admin number: ");
                    string AdminInput = Console.ReadLine();

                    if (Admin == AdminInput)

                        Console.Write("Enter the claim number of the item found: ");
                    string checkclaimNumber = Console.ReadLine();


                    if (checkclaimNumber == claimNumber)

                        Console.Write("Enter item description: ");
                    itemDescription = Console.ReadLine();

                    Itemfound = true;
                    Console.WriteLine("Item recorded and marked as found");
                }

                else if (checklogin == "2")
                {
                    Console.Write("Enter your claim number: ");
                    string studentCheck = Console.ReadLine();

                    if (studentCheck == claimNumber)
                    {
                        if (Itemfound)
                        {
                            Console.WriteLine($"Your item has been found. Description: {itemDescription}");
                        }

                        Console.WriteLine("your item was found");
                        Console.WriteLine("Description:" + itemDescription);
                    }
                    else
                    {
                        Console.WriteLine("your item has not found yet");
                    }
                    Console.Write("ClaimNumber not recognized");
                }
                else
                {
                    Console.WriteLine("Invalid input. Please try again."); 
                   
                }

                Console.WriteLine("Enter 1 - for admin/guard login");
                Console.WriteLine("Enter 2 - to check if your items was found");
                Console.WriteLine("Enter x - to exit");
                Console.WriteLine("User input:");
                checklogin = Console.ReadLine();
            }
        }
    }
}

                        



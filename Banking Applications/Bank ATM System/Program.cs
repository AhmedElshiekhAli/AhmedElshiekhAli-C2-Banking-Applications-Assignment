using System.Net.NetworkInformation;

namespace Bank_ATM_System
{
    internal class Program
    {
        static bool IsDigit(string? S)
        {
            return !String.IsNullOrWhiteSpace(S) && S.All(char.IsDigit);
        }
        static void Main(string[] args)
        {
            // 1.1 Customer Authentication
            for (int i = 3; i >= 1; i--)
            {
                Console.Write("Enter PIN: ");

                string? PIN = Console.ReadLine();
                bool Auth = true;
                bool isDigit = IsDigit(PIN);
                if (!isDigit || PIN?.Length != 4)
                {
                    Auth = false;
                }
                const string password = "1234";
                if (Auth)
                {
                    if (PIN == password)
                    {
                        break;
                    }
                }
                if (!Auth)
                {
                    Console.WriteLine($"Enter Valid PIN | Attempts left: {i - 1}");
                }
                else
                {
                    Console.WriteLine($"Wrong PIN | Attempts left: {i - 1}");
                }
                
                if (i == 1)
                {
                    Console.WriteLine("Access blocked | Too many wrong attempts.");
                    return;
                }
            }
            //1.2 ATM Services
            decimal initialMoney = 15_000m;
            while (true)
            {
                int numberServes = 0;
                bool check = true;
                while (true)
                {
                    if (check)
                    {
                        Console.WriteLine("Enter: Check Balance = 1, Withdraw Cash = 2,Deposit Cash = 3,Exit = 4");
                    }
                    else
                    {
                        Console.WriteLine("Invalid choice. Please enter 1, 2, 3, or 4.");

                    }
                    Console.Write("Enter Vaild Choice: ");
                    string? choseServes = Console.ReadLine();
                    if (IsDigit(choseServes) && choseServes?.Length == 1)
                    {
                        numberServes = int.Parse(choseServes);
                        if (numberServes >= 1 && numberServes <= 4)
                        {
                            break;
                        }
                    }
                    check = false;
                }
                if (numberServes == 4)
                {
                    Console.WriteLine("Thank you for using the ATM. Goodbye!");
                    break;
                }
                switch (numberServes)
                {
                    case 1:
                        Console.WriteLine($"Current Balance: {initialMoney} EGP");
                        break;
                    case 2:

                        break;
                    case 3:

                        break;
                }

            }
            
        }
    }
}

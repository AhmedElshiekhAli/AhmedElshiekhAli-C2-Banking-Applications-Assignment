namespace Bank_ATM_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1.1 Customer Authentication
            for (int i = 3; i >= 1; i--)
            {
                Console.Write("Enter PIN: ");

                string? PIN = Console.ReadLine();
                bool Auth = true;
                bool isDigit = !String.IsNullOrWhiteSpace(PIN) && PIN.All(char.IsDigit);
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
            Console.WriteLine("Correct Password");
        }
    }
}

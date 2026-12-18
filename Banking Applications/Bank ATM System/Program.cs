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
            decimal initialMoney = 15000m;
            decimal currentMoney = initialMoney;
            int numberServes = 0;
            decimal TodayWithdraw = 0m;
            int notes200 = 20;
            int notes100 = 30;
            decimal mxTodayDeposit = 1000m;
            decimal TodayDeposit = 0m;
            decimal mnWithdraw = 100m, mxtodaywithdraw = 6000m, mxWithdraw = 5000m;
            while (true)
            {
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
                    Console.WriteLine("===== SESSION SUMMARY =====");
                    Console.WriteLine($"Opening balance : {currentMoney:N2} EGP");
                    Console.WriteLine($"Total withdrawn : {TodayWithdraw:N2} EGP");
                    Console.WriteLine($"Total deposited : {TodayDeposit:N2} EGP");
                    Console.WriteLine($"Final balance   : {initialMoney:N2} EGP");
                    Console.WriteLine((initialMoney>currentMoney)? "Balance status : Increased": "Balance status: Decreased");
                    break;
                }
                switch (numberServes)
                {
                    case 1:
                        Console.WriteLine($"Current Balance: {initialMoney} EGP");
                        break;
                    case 2:
                        // Withdraw
                        bool check_withdraw = true;
                        while (true)
                        {
                            decimal remainingDaily = mxtodaywithdraw - TodayWithdraw;
                            if (check_withdraw) Console.Write("Amount to withdraw: ");
                            else Console.Write("Rejected: Invalid input. Please enter numbers only. ");
                            string? withdraw = Console.ReadLine();

                            if (IsDigit(withdraw) && decimal.TryParse(withdraw, out decimal withdrawMoney))
                            {
                                if (withdrawMoney % 100 != 0)
                                {
                                    Console.WriteLine("Rejected: Amount must be a multiple of 100 EGP.");
                                    break;
                                }
                                if (withdrawMoney < mnWithdraw)
                                {
                                    Console.WriteLine($"Rejected: Minimum withdrawal is {mnWithdraw} EGP.");
                                    break;
                                }
                                if (withdrawMoney > mxWithdraw)
                                {
                                    Console.WriteLine($"Rejected: Maximum withdrawal per transaction is {mxWithdraw} EGP.");
                                    break;
                                }
                                if (withdrawMoney > remainingDaily)
                                {
                                    Console.WriteLine($"Rejected: Exceeds daily limit. Remaining today: {remainingDaily} EGP.");
                                    break;
                                }
                                if (withdrawMoney > initialMoney)
                                {
                                    Console.WriteLine("Rejected: not enough balance.");
                                    break;
                                }
                                int want200 = (int)(withdrawMoney / 200m);
                                int use200 = Math.Min(want200, notes200);
                                decimal totalmonay200 = use200 * 200m;
                                decimal aftermoney200 = withdrawMoney - totalmonay200;
                                int want100 = (int)(aftermoney200 / 100m);

                                if (want100 > notes100)
                                {
                                    Console.WriteLine($"Rejected: ATM cannot dispense the exact amount with available banknotes. only {notes100*100} EGP is left in the ATM. Balance: {initialMoney}");
                                    break;
                                }
                                initialMoney -= withdrawMoney;
                                TodayWithdraw += withdrawMoney;
                                notes200 -= use200;
                                notes100 -= want100;

                                Console.WriteLine($"Take: {use200} x 200 , {want100} x 100 ");
                                break;
                            }
                            else
                            {
                                check_withdraw = false;
                            }
                           
                        }
                        break;
                    case 3:
                        //1.4 Cash Deposit
                        Console.Write("How many notes do you want to deposit? ");
                        string? deposit=Console.ReadLine();
                        bool checmxtoday = true;
                        if(IsDigit(deposit)&&int.TryParse(deposit,out int number)&&number>0)
                        {
                            int cashDeposit200 = 0;
                            int cashDeposit100 = 0;
                            int rejectedNotes = 0;
                            int countNumberDisposit = 0;
                            for (int i = 1; i <= number; i++)
                            {
                                Console.Write($"Enter note {i} value(100 or 200):");
                                string? valuenotes=Console.ReadLine();
                                if(!IsDigit(valuenotes)||!int.TryParse(valuenotes,out int valuenotesnumber)||(valuenotesnumber != 100&& valuenotesnumber!=200))
                                {
                                    Console.WriteLine("Rejected: Only 100 and 200 EGP notes are accepted.");
                                    rejectedNotes++;
                                    continue;
                                }

                                decimal currentmount = (cashDeposit200 * 200m) + (cashDeposit100 * 100m);
                                if (TodayDeposit + currentmount + valuenotesnumber > mxTodayDeposit)
                                {
                                    checmxtoday = false;
                                    break;
                                }
                                if (valuenotesnumber == 200) cashDeposit200++;
                                else cashDeposit100++;
                                countNumberDisposit++;
                            }
                            TodayDeposit += cashDeposit200 * 200 + cashDeposit100 * 100;
                            initialMoney += TodayDeposit;
                            notes200 += cashDeposit200;
                            notes100+= cashDeposit100;
                            if (checmxtoday == false)
                            {
                                Console.WriteLine($"{countNumberDisposit} are accepted, then the ATM stops. Deposit {TodayDeposit},balance: {initialMoney}");
                            }
                            Console.WriteLine($"Deposit successful: {TodayDeposit} EGP ({cashDeposit200} x 200, {cashDeposit100} x 100) | Rejected notes: {rejectedNotes},balance: {initialMoney}");
                        }
                        else
                        {
                            Console.WriteLine("Rejected: Please enter a valid number of notes.");
                        }
                        break;
                }

            }
            
        }
    }
}

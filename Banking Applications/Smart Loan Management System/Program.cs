using System.Globalization;

namespace Smart_Loan_Management_System
{
    internal class Program
    {
       
        public static DateOnly Date(string? s)
        {
            bool vaild=DateOnly.TryParseExact(s,"dd/MM/yyyy", CultureInfo.InvariantCulture,DateTimeStyles.None, out DateOnly applicationDate);
            return applicationDate;
        }
        static void Main(string[] args)
        {
            // task 1 Read Variable
            Console.Write("Application Date: ");
            string? applicationDate=Console.ReadLine();
            DateOnly Application= Date(applicationDate);
            Console.Write("Full Name: ");
            string? fullName=Console.ReadLine();
            Console.Write("National ID: ");
            string? nationalId=Console.ReadLine();
            Console.Write("Email: ");
            string? email=Console.ReadLine();
            Console.Write("Date of birth: ");
            string? dateOfbirth=Console.ReadLine();
            DateOnly dateOfBirthDateOnly= Date(dateOfbirth);
            Console.Write("Employment start date: ");
            string? Employmentstartdate=Console.ReadLine();
            DateOnly Employmentstart_date = Date(Employmentstartdate);
            Console.Write("Monthly net income: ");
            string? MonthlyNetIncome=Console.ReadLine();
            decimal.TryParse(MonthlyNetIncome, out decimal MonthlyNet_Income);
            Console.Write("Monthly living expenses: ");
            string? MonthlyLivingExpenses=Console.ReadLine();
            decimal.TryParse(MonthlyLivingExpenses, out decimal Monthly_Living_Expenses);
            Console.Write("Existing monthly debt");
            Console.Write("Existing monthly debt: ");
            string? existingMonthlyDebt = Console.ReadLine();
            decimal.TryParse(existingMonthlyDebt, out decimal existingMonthly_Debt);
            Console.Write("Requested amount: ");
            string? requestedAmount = Console.ReadLine();
            decimal.TryParse(requestedAmount, out decimal requested_Amount);
            Console.Write("Duration in months: ");
            string? durationInMonths = Console.ReadLine();
            int.TryParse(durationInMonths, out int duration_InMonths);
            Console.Write("Annual interest rate: ");
            string? annualInterestRate = Console.ReadLine();
            decimal.TryParse(annualInterestRate, out decimal annualInterest_Rate);
            //validation
            if (nationalId?.Length != 14 || !nationalId.All(char.IsDigit))
            {
                Console.WriteLine("Error: National identification number must contain exactly 14 digits.");
                return;
            }
            if(Application<dateOfBirthDateOnly)
            {
                Console.WriteLine("Error: Date of birth cannot be in the future.");
                return;
            }
            if(Employmentstart_date> Application)
            {
                Console.WriteLine("Error: Employment start date cannot be in the future.");
                return;
            }
            if(Employmentstart_date< dateOfBirthDateOnly)
            {
                Console.WriteLine("Error: Employment start date cannot be earlier than the date of birth.");
                return;
            }
            if (MonthlyNet_Income <= 0)
            {
                Console.WriteLine("Error: Monthly net income must be greater than zero.");
                return;
            }
            if (Monthly_Living_Expenses < 0)
            {
                Console.WriteLine("Error: Monthly living expenses cannot be negative.");
                return;
            }
            if (existingMonthly_Debt < 0)
            {
                Console.WriteLine("Error: Existing monthly debt payments cannot be negative.");
                return;
            }
            if (requested_Amount <= 0)
            {
                Console.WriteLine("Error: Requested financing amount must be greater than zero.");
                return;
            }
            if (duration_InMonths <= 0)
            {
                Console.WriteLine("Error: Financing duration must be greater than zero.");
                return;
            }
            if (annualInterest_Rate < 0)
            {
                Console.WriteLine("Error: Annual interest rate cannot be negative.");
                return;
            }

        }
    }
}

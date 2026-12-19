using System.Globalization;

namespace Smart_Loan_Management_System
{
    internal class Program
    {
        static bool IsDigit(string? S)
        {
            return !String.IsNullOrWhiteSpace(S) && S.All(char.IsDigit);
        }
        public static DateOnly Date(string? s)
        {
            bool vaild = DateOnly.TryParseExact(s, "dd/MM/yyyy", out DateOnly applicationDate);
            return applicationDate;
        }
        public static string Formating(string fullName)
        {
            fullName = fullName.Trim();
            string[] test = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < test.Length; i++)
            {
                string testidx = test[i];
                string testindex = char.ToUpper(testidx[0]) + testidx.Substring(1);
                test[i] = testindex;
            }
            fullName = String.Join(' ', test);
            return fullName;
        }
        static void Main(string[] args)
        {
            // task 1 Read Variable
            Console.Write("Application Date: ");
            string? applicationDate = Console.ReadLine();
            DateOnly Application_Date = Date(applicationDate);
            Console.Write("Full Name: ");
            string? fullName = Console.ReadLine();
            Console.Write("National ID: ");
            string? nationalId = Console.ReadLine();
            Console.Write("Email: ");
            string? email = Console.ReadLine();
            Console.Write("Date of birth: ");
            string? dateOfbirth = Console.ReadLine();
            DateOnly dateOfBirthDateOnly = Date(dateOfbirth);
            Console.Write("Employment start date: ");
            string? Employmentstartdate = Console.ReadLine();
            DateOnly Employmentstart_date = Date(Employmentstartdate);
            Console.Write("Monthly net income: ");
            string? MonthlyNetIncome = Console.ReadLine();
            decimal.TryParse(MonthlyNetIncome, out decimal MonthlyNet_Income);
            Console.Write("Monthly living expenses: ");
            string? MonthlyLivingExpenses = Console.ReadLine();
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
            annualInterest_Rate /= 100m;
            //validation
            if (nationalId?.Length != 14 || !nationalId.All(char.IsDigit))
            {
                Console.WriteLine("Error: National identification number must contain exactly 14 digits.");
                return;
            }
            if (Application_Date < dateOfBirthDateOnly)
            {
                Console.WriteLine("Error: Date of birth cannot be in the future.");
                return;
            }
            if (Employmentstart_date > Application_Date)
            {
                Console.WriteLine("Error: Employment start date cannot be in the future.");
                return;
            }
            if (Employmentstart_date < dateOfBirthDateOnly)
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
            //task 3 
            // fullname
            if (String.IsNullOrWhiteSpace(fullName))
            {
                Console.WriteLine("Name is required");
                return;
            }
            string newFullName = Formating(fullName);
            //email
            if (String.IsNullOrWhiteSpace(email))
            {
                Console.WriteLine("Email is Required");
                return;
            }
            string newemail = email.Trim();
            newemail = newemail.ToLower();
            // nationalId
            if (!IsDigit(nationalId))
            {
                Console.WriteLine("National ID require");
                return;
            }
            string newNationalId = "**********";
            newNationalId += nationalId.Substring(10, 4);
            // Customer Reference
            string customarReference = "LN-";
            customarReference += Application_Date.Year;
            customarReference += Application_Date.Month;
            customarReference += Application_Date.Day;
            customarReference += "-";
            customarReference += nationalId.Substring(10, 4);
            //Age
            var Age = Application_Date.Year - dateOfBirthDateOnly.Year;
            if (Application_Date.Month < dateOfBirthDateOnly.Month || Application_Date.Month == dateOfBirthDateOnly.Month && Application_Date.Day < dateOfBirthDateOnly.Day)
            {
                Age--;
            }
            //Employment Duration
            int difyear = (Application_Date.Year - Employmentstart_date.Year) * 12;
            int difmonth = Application_Date.Month - Employmentstart_date.Month;
            int totalmonth = difmonth + difyear;
            if (Employmentstart_date.Day > Application_Date.Day)
            {
                totalmonth--;
            }
            //Flat Interest
            decimal totalInterest = (requested_Amount * annualInterest_Rate * duration_InMonths) / 12m;
            decimal totalRepayment = totalInterest + requested_Amount;
            decimal monthlyInstallment = totalRepayment / duration_InMonths;
            //Reducing Balance
            // افترض هنا إن annualInterest_Rate داخلة كنسبة مئوية (مثلاً 18) ولم تُقسم على 100 من قبل
            decimal annualRateDecimal = annualInterest_Rate / 100m;
            decimal monthlyRate = annualRateDecimal / 12m;

            // 1) Flat Interest
            decimal flatTotalInterest = Math.Round(
                (requested_Amount * annualRateDecimal * duration_InMonths) / 12m,
                2,
                MidpointRounding.AwayFromZero
            );
            decimal flatTotalRepayment = Math.Round(
                requested_Amount + flatTotalInterest,
                2,
                MidpointRounding.AwayFromZero
            );
            decimal flatMonthlyInstallment = Math.Round(
                flatTotalRepayment / duration_InMonths,
                2,
                MidpointRounding.AwayFromZero
            );

            // 2) Reducing Balance
            decimal reducingMonthlyInstallment;
            decimal reducingTotalInterest = 0m;
            decimal remainingBalance = requested_Amount;
            if (annualInterest_Rate == 0m)
            {
                reducingMonthlyInstallment = Math.Round(
                    requested_Amount / duration_InMonths,
                    2,
                    MidpointRounding.AwayFromZero
                );

                for (int month = 1; month <= duration_InMonths; month++)
                {
                    decimal principalForMonth = (month == duration_InMonths)
                        ? remainingBalance
                        : Math.Min(reducingMonthlyInstallment, remainingBalance);

                    remainingBalance -= principalForMonth;
                }
            }
            else
            {
                double factor = Math.Pow((double)(1m + monthlyRate), duration_InMonths);
                decimal factorDecimal = (decimal)factor;

                decimal rawPayment = requested_Amount * (monthlyRate * factorDecimal) / (factorDecimal - 1m);
                reducingMonthlyInstallment = Math.Round(rawPayment, 2, MidpointRounding.AwayFromZero);

                for (int month = 1; month <= duration_InMonths; month++)
                {
                    decimal interestForMonth = Math.Round(
                        remainingBalance * monthlyRate,
                        2,
                        MidpointRounding.AwayFromZero
                    );
                    reducingTotalInterest += interestForMonth;

                    decimal principalForMonth = reducingMonthlyInstallment - interestForMonth;
                    if (month == duration_InMonths || principalForMonth > remainingBalance)
                    {
                        principalForMonth = remainingBalance;
                    }

                    remainingBalance -= principalForMonth;
                }
            }
            decimal reducingTotalRepayment = Math.Round(
                requested_Amount + reducingTotalInterest,
                2,
                MidpointRounding.AwayFromZero
            );
            decimal monthlyDiff = Math.Abs(flatMonthlyInstallment - reducingMonthlyInstallment);
            decimal interestDiff = Math.Abs(flatTotalInterest - reducingTotalInterest);
            decimal totalDiff = Math.Abs(flatTotalRepayment - reducingTotalRepayment);
            Console.WriteLine(flatTotalInterest.ToString("N2"));
            Console.WriteLine(flatTotalRepayment.ToString("N2"));
            Console.WriteLine(flatMonthlyInstallment.ToString("N2"));
            Console.WriteLine(reducingMonthlyInstallment.ToString("N2"));
            Console.WriteLine(reducingTotalInterest.ToString("N2"));
            Console.WriteLine(reducingTotalRepayment.ToString("N2"));
        }
    }
}

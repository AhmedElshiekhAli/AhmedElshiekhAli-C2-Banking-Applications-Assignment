using System.Globalization;

namespace Smart_Loan_Management_System
{
    internal record RepaymentRow(
        int Month,
        DateOnly DueDate,
        decimal OpeningBalance,
        decimal Payment,
        decimal Interest,
        decimal Principal,
        decimal ClosingBalance
    );

    internal class Program
    {
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        static bool IsDigit(string? s)
        {
            return !string.IsNullOrWhiteSpace(s) && s.All(char.IsDigit);
        }

        public static bool TryParseDate(string? s, out DateOnly date)
        {
            return DateOnly.TryParseExact(
                s?.Trim(),
                "dd/MM/yyyy",
                Inv,
                DateTimeStyles.None,
                out date
            );
        }

        public static string FormatFullName(string fullName)
        {
            string[] parts = fullName.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < parts.Length; i++)
            {
                string part = parts[i].ToLowerInvariant();
                parts[i] = char.ToUpperInvariant(part[0]) + part[1..];
            }
            return string.Join(' ', parts);
        }

        static void Main(string[] args)
        {
            // Task 1: Read Inputs
            Console.Write("Application Date: ");
            string? applicationDateRaw = Console.ReadLine();
            TryParseDate(applicationDateRaw, out DateOnly applicationDate);

            Console.Write("Full Name: ");
            string? fullNameRaw = Console.ReadLine();

            Console.Write("National ID: ");
            string? nationalIdRaw = Console.ReadLine();

            Console.Write("Email: ");
            string? emailRaw = Console.ReadLine();

            Console.Write("Date of birth: ");
            string? dateOfBirthRaw = Console.ReadLine();
            TryParseDate(dateOfBirthRaw, out DateOnly dateOfBirth);

            Console.Write("Employment start date: ");
            string? employmentStartRaw = Console.ReadLine();
            TryParseDate(employmentStartRaw, out DateOnly employmentStartDate);

            Console.Write("Monthly net income: ");
            decimal.TryParse(Console.ReadLine(), NumberStyles.Number, Inv, out decimal monthlyNetIncome);

            Console.Write("Monthly living expenses: ");
            decimal.TryParse(Console.ReadLine(), NumberStyles.Number, Inv, out decimal monthlyLivingExpenses);

            Console.Write("Existing monthly debt: ");
            decimal.TryParse(Console.ReadLine(), NumberStyles.Number, Inv, out decimal existingMonthlyDebt);

            Console.Write("Requested amount: ");
            decimal.TryParse(Console.ReadLine(), NumberStyles.Number, Inv, out decimal requestedAmount);

            Console.Write("Duration in months: ");
            int.TryParse(Console.ReadLine(), NumberStyles.Integer, Inv, out int durationInMonths);

            Console.Write("Annual interest rate: ");
            decimal.TryParse(Console.ReadLine(), NumberStyles.Number, Inv, out decimal annualInterestRateInput);

            // Task 2: Input Validation (first error only)
            if (string.IsNullOrWhiteSpace(fullNameRaw))
            {
                Console.WriteLine("Error: Full name is required.");
                return;
            }
            if (string.IsNullOrWhiteSpace(emailRaw) || !emailRaw.Contains('@'))
            {
                Console.WriteLine("Error: Valid email address is required.");
                return;
            }
            if (nationalIdRaw?.Length != 14 || !IsDigit(nationalIdRaw))
            {
                Console.WriteLine("Error: National identification number must contain exactly 14 digits.");
                return;
            }
            if (applicationDate < dateOfBirth)
            {
                Console.WriteLine("Error: Date of birth cannot be in the future.");
                return;
            }
            if (employmentStartDate > applicationDate)
            {
                Console.WriteLine("Error: Employment start date cannot be in the future.");
                return;
            }
            if (employmentStartDate < dateOfBirth)
            {
                Console.WriteLine("Error: Employment start date cannot be earlier than the date of birth.");
                return;
            }
            if (monthlyNetIncome <= 0m)
            {
                Console.WriteLine("Error: Monthly net income must be greater than zero.");
                return;
            }
            if (monthlyLivingExpenses < 0m)
            {
                Console.WriteLine("Error: Monthly living expenses cannot be negative.");
                return;
            }
            if (existingMonthlyDebt < 0m)
            {
                Console.WriteLine("Error: Existing monthly debt payments cannot be negative.");
                return;
            }
            if (requestedAmount <= 0m)
            {
                Console.WriteLine("Error: Requested financing amount must be greater than zero.");
                return;
            }
            if (durationInMonths <= 0)
            {
                Console.WriteLine("Error: Financing duration must be greater than zero.");
                return;
            }
            if (annualInterestRateInput < 0m)
            {
                Console.WriteLine("Error: Annual interest rate cannot be negative.");
                return;
            }

            // Task 3: Cleaning & Derived Profile Metrics
            string cleanedFullName = FormatFullName(fullNameRaw);
            string cleanedEmail = emailRaw.Trim().ToLowerInvariant();
            string emailProvider = cleanedEmail[(cleanedEmail.IndexOf('@') + 1)..];
            string maskedNationalId = "**********" + nationalIdRaw[^4..];
            string customerReference = $"LN-{applicationDate.ToString("yyyyMMdd", Inv)}-{nationalIdRaw[^4..]}";

            int age = applicationDate.Year - dateOfBirth.Year;
            if (applicationDate.Month < dateOfBirth.Month ||
                (applicationDate.Month == dateOfBirth.Month && applicationDate.Day < dateOfBirth.Day))
            {
                age--;
            }

            int employmentMonths = (applicationDate.Year - employmentStartDate.Year) * 12 +
                                   (applicationDate.Month - employmentStartDate.Month);
            if (applicationDate.Day < employmentStartDate.Day)
            {
                employmentMonths--;
            }

            // Task 4: Financing Plans Comparison (Flat vs. Reducing Balance)
            decimal annualRate = annualInterestRateInput / 100m;
            decimal monthlyRate = annualRate / 12m;

            decimal flatTotalInterest = Math.Round(
                requestedAmount * annualRate * (durationInMonths / 12m),
                2,
                MidpointRounding.AwayFromZero
            );
            decimal flatTotalRepayment = Math.Round(
                requestedAmount + flatTotalInterest,
                2,
                MidpointRounding.AwayFromZero
            );
            decimal flatMonthlyInstallment = Math.Round(
                flatTotalRepayment / durationInMonths,
                2,
                MidpointRounding.AwayFromZero
            );

            decimal reducingMonthlyInstallment;
            if (annualInterestRateInput == 0m)
            {
                reducingMonthlyInstallment = Math.Round(
                    requestedAmount / durationInMonths,
                    2,
                    MidpointRounding.AwayFromZero
                );
            }
            else
            {
                double factor = Math.Pow((double)(1m + monthlyRate), durationInMonths);
                decimal factorDecimal = (decimal)factor;
                decimal rawPayment = requestedAmount * (monthlyRate * factorDecimal) / (factorDecimal - 1m);
                reducingMonthlyInstallment = Math.Round(rawPayment, 2, MidpointRounding.AwayFromZero);
            }
            List<RepaymentRow> schedule = new();
            decimal opening = requestedAmount;
            decimal reducingTotalInterest = 0m;
            int anchorDay = applicationDate.Day;

            for (int month = 1; month <= durationInMonths; month++)
            {
                DateOnly baseMonth = applicationDate.AddMonths(month);
                int daysInMonth = DateTime.DaysInMonth(baseMonth.Year, baseMonth.Month);
                DateOnly dueDate = new(baseMonth.Year, baseMonth.Month, Math.Min(anchorDay, daysInMonth));

                decimal interest = Math.Round(opening * monthlyRate, 2, MidpointRounding.AwayFromZero);
                reducingTotalInterest += interest;

                decimal payment;
                decimal principal;
                decimal closing;

                if (month == durationInMonths)
                {
                    principal = opening;
                    payment = Math.Round(opening + interest, 2, MidpointRounding.AwayFromZero);
                    closing = 0.00m;
                }
                else
                {
                    payment = reducingMonthlyInstallment;
                    principal = Math.Round(payment - interest, 2, MidpointRounding.AwayFromZero);
                    closing = Math.Round(opening - principal, 2, MidpointRounding.AwayFromZero);
                }

                schedule.Add(new RepaymentRow(month, dueDate, opening, payment, interest, principal, closing));
                opening = closing;
            }

            decimal reducingTotalRepayment = Math.Round(
                requestedAmount + reducingTotalInterest,
                2,
                MidpointRounding.AwayFromZero
            );

            decimal monthlyDiff = Math.Abs(flatMonthlyInstallment - reducingMonthlyInstallment);
            decimal interestDiff = Math.Abs(flatTotalInterest - reducingTotalInterest);
            decimal totalDiff = Math.Abs(flatTotalRepayment - reducingTotalRepayment);

            string lowerTotalCostPlan = flatTotalRepayment == reducingTotalRepayment
                ? "Same Total Cost"
                : (reducingTotalRepayment < flatTotalRepayment ? "Reducing Balance" : "Flat Interest");

            // Task 5: Financial Position (uses Reducing Balance installment)
            decimal disposableIncomeBefore = monthlyNetIncome - monthlyLivingExpenses;
            decimal currentDtiPercent = (existingMonthlyDebt / monthlyNetIncome) * 100m;
            decimal totalDebtAfter = existingMonthlyDebt + reducingMonthlyInstallment;
            decimal updatedDtiPercent = (totalDebtAfter / monthlyNetIncome) * 100m;
            decimal remainingIncome = monthlyNetIncome - monthlyLivingExpenses - totalDebtAfter;

            // Task 6: Eligibility & Risk Assessment
            List<string> rejectionReasons = new();

            if (age < 21 || age > 60)
                rejectionReasons.Add("Customer age must be between 21 and 60 years.");
            if (monthlyNetIncome < 5000m)
                rejectionReasons.Add("Monthly net income must be at least 5,000.00 EGP.");
            if (employmentMonths < 6)
                rejectionReasons.Add("Employment duration must be at least 6 completed months.");
            if (durationInMonths < 6 || durationInMonths > 60)
                rejectionReasons.Add("Financing duration must be between 6 and 60 months.");
            if (requestedAmount > 500000m)
                rejectionReasons.Add("Requested financing amount must not exceed 500,000.00 EGP.");
            if (updatedDtiPercent > 40m)
                rejectionReasons.Add("Updated debt-to-income ratio must not exceed 40.00%.");
            if (remainingIncome < 2000m)
                rejectionReasons.Add("Remaining monthly income must be at least 2,000.00 EGP.");

            string riskLevel = updatedDtiPercent <= 20m ? "Low Risk"
                : updatedDtiPercent <= 30m ? "Medium Risk"
                : updatedDtiPercent <= 40m ? "High Risk"
                : "Unacceptable Risk";

            bool isApproved = rejectionReasons.Count == 0;
            string decision = isApproved ? "APPROVED" : "REJECTED";
            string line = new('=', 94);
            string sep = new('-', 94);

            Console.WriteLine(line);
            Console.WriteLine("                       SMART LOAN MANAGEMENT SYSTEM - FINANCING REPORT");
            Console.WriteLine(line);
            Console.WriteLine($"{"Customer Reference",-38}: {customerReference}");
            Console.WriteLine($"{"Application Date",-38}: {applicationDate.ToString("dd/MM/yyyy", Inv)}");
            Console.WriteLine(sep);

            Console.WriteLine("CUSTOMER PROFILE");
            Console.WriteLine($"{"Full Name",-38}: {cleanedFullName}");
            Console.WriteLine($"{"National ID",-38}: {maskedNationalId}");
            Console.WriteLine($"{"Email",-38}: {cleanedEmail}");
            Console.WriteLine($"{"Email Provider",-38}: {emailProvider}");
            Console.WriteLine($"{"Date of Birth",-38}: {dateOfBirth.ToString("dd/MM/yyyy", Inv)}");
            Console.WriteLine($"{"Age",-38}: {age} years");
            Console.WriteLine($"{"Employment Start Date",-38}: {employmentStartDate.ToString("dd/MM/yyyy", Inv)}");
            Console.WriteLine($"{"Employment Duration",-38}: {employmentMonths} months");
            Console.WriteLine(sep);

            Console.WriteLine("REQUESTED FINANCING");
            Console.WriteLine($"{"Financing Amount",-38}: {requestedAmount.ToString("N2", Inv)} EGP");
            Console.WriteLine($"{"Financing Duration",-38}: {durationInMonths} months");
            Console.WriteLine($"{"Annual Interest Rate",-38}: {annualInterestRateInput.ToString("N2", Inv)}%");
            Console.WriteLine(sep);

            Console.WriteLine("FINANCIAL POSITION");
            Console.WriteLine($"{"Monthly Net Income",-38}: {monthlyNetIncome.ToString("N2", Inv)} EGP");
            Console.WriteLine($"{"Monthly Living Expenses",-38}: {monthlyLivingExpenses.ToString("N2", Inv)} EGP");
            Console.WriteLine($"{"Existing Monthly Debt Payments",-38}: {existingMonthlyDebt.ToString("N2", Inv)} EGP");
            Console.WriteLine($"{"Disposable Income Before Financing",-38}: {disposableIncomeBefore.ToString("N2", Inv)} EGP");
            Console.WriteLine($"{"Current Debt-to-Income Ratio",-38}: {currentDtiPercent.ToString("N2", Inv)}%");
            Console.WriteLine($"{"Total Monthly Debt After Financing",-38}: {totalDebtAfter.ToString("N2", Inv)} EGP");
            Console.WriteLine($"{"Updated Debt-to-Income Ratio",-38}: {updatedDtiPercent.ToString("N2", Inv)}%");
            Console.WriteLine($"{"Remaining Monthly Income",-38}: {remainingIncome.ToString("N2", Inv)} EGP");
            Console.WriteLine(sep);

            Console.WriteLine("FINANCING PLANS COMPARISON");
            Console.WriteLine($"{"EGP",-31}{"Flat Interest",18}{"Reducing Balance",22}{"Difference",23}");
            Console.WriteLine($"{"Monthly Installment",-35}{flatMonthlyInstallment.ToString("N2", Inv),14}{reducingMonthlyInstallment.ToString("N2", Inv),22}{monthlyDiff.ToString("N2", Inv),23}");
            Console.WriteLine($"{"Total Interest",-35}{flatTotalInterest.ToString("N2", Inv),14}{reducingTotalInterest.ToString("N2", Inv),22}{interestDiff.ToString("N2", Inv),23}");
            Console.WriteLine($"{"Total Repayment",-35}{flatTotalRepayment.ToString("N2", Inv),14}{reducingTotalRepayment.ToString("N2", Inv),22}{totalDiff.ToString("N2", Inv),23}");
            Console.WriteLine($"{"Lower Total Cost",-38}: {lowerTotalCostPlan}");
            Console.WriteLine(sep);

            Console.WriteLine("RISK AND ELIGIBILITY");
            Console.WriteLine($"{"Risk Classification",-38}: {riskLevel}");
            Console.WriteLine($"{"Application Decision",-38}: {decision}");

            if (!isApproved)
            {
                Console.WriteLine("Rejection Reasons:");
                foreach (string reason in rejectionReasons)
                    Console.WriteLine($"- {reason}");
            }
            else
            {
                Console.WriteLine($"{"First Payment Date",-38}: {schedule[0].DueDate.ToString("dd/MM/yyyy", Inv)}");
                Console.WriteLine($"{"Final Payment Date",-38}: {schedule[^1].DueDate.ToString("dd/MM/yyyy", Inv)}");
                Console.WriteLine(sep);

                Console.WriteLine("MONTHLY REPAYMENT SCHEDULE (REDUCING BALANCE, EGP)");
                Console.WriteLine($"{"No.",3}  {"Due Date",-10}  {"Opening Balance",17}  {"Payment",12}  {"Interest",10}  {"Principal",11}  {"Closing Balance",15}");
                foreach (RepaymentRow row in schedule)
                {
                    Console.WriteLine(
                        $"{row.Month,3}  {row.DueDate.ToString("dd/MM/yyyy", Inv),-10}  " +
                        $"{row.OpeningBalance.ToString("N2", Inv),17}  " +
                        $"{row.Payment.ToString("N2", Inv),12}  " +
                        $"{row.Interest.ToString("N2", Inv),10}  " +
                        $"{row.Principal.ToString("N2", Inv),11}  " +
                        $"{row.ClosingBalance.ToString("N2", Inv),15}"
                    );
                }
            }

            Console.WriteLine(line);
        }
    }
}
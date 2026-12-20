# AhmedElshiekhAli-C2-Banking-Applications-Assignment
Assignment repo for assignment/1-19 ([C2] Banking Applications Assignment)
## First: Bank ATM System
```
A console-based ATM written in C# that provides secure 4-digit PIN authentication with a 3-attempt lockout. It supports balance inquiries,
cash withdrawals (100 EGP multiples, 5,000 max/tx, 10,000 daily limit) with smart banknote prioritization (200s then 100s), 
and cash deposits (100/200 EGP notes, 20,000 daily limit). The application uses decimal for precise financial calculations and maintains persistent global state for user balances,
daily limits, and ATM banknote inventory across continuous transactions.
```
## Second Smart Loan Management System
```markdown
# Smart Loan Management System
C# console application implementing validated loan intake, customer profile formatting, and Flat vs. Reducing Balance interest comparisons.
Includes 7-policy eligibility checks, risk classification (`Low Risk` to `Unacceptable Risk`), and end-of-month repayment scheduling.
Uses `DateOnly` (`dd/MM/yyyy`), `CultureInfo.InvariantCulture`, `decimal` math with `MidpointRounding.AwayFromZero`, and `N2` report formatting.
Run with `dotnet run` and verify against the Mona sample case (`LN-20270115-2346`) and edge-case tests.
```
How run Project : dotnet run in power shell
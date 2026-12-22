using System.Globalization;

Console.WriteLine("===== SMART LOAN MANAGEMENT SYSTEM =====");

// ==================== Customer Information ====================

Console.Write("Application date (DD/MM/YYYY): ");
DateTime applicationDate = DateTime.ParseExact(
    Console.ReadLine()!,
    "dd/MM/yyyy",
    CultureInfo.InvariantCulture);

Console.Write("Full name: ");
string fullName = Console.ReadLine()!;

Console.Write("National ID: ");
string nationalId = Console.ReadLine()!;

Console.Write("Email: ");
string email = Console.ReadLine()!;

Console.Write("Date of birth (DD/MM/YYYY): ");
DateTime dateOfBirth = DateTime.ParseExact(
    Console.ReadLine()!,
    "dd/MM/yyyy",
    CultureInfo.InvariantCulture);


// ==================== Employment and Income ====================

Console.Write("Employment start date (DD/MM/YYYY): ");
DateTime employmentStartDate = DateTime.ParseExact(
    Console.ReadLine()!,
    "dd/MM/yyyy",
    CultureInfo.InvariantCulture);

Console.Write("Monthly net income: ");
decimal monthlyNetIncome = decimal.Parse(Console.ReadLine()!,
    CultureInfo.InvariantCulture);

Console.Write("Monthly living expenses: ");
decimal monthlyLivingExpenses = decimal.Parse(Console.ReadLine()!,
    CultureInfo.InvariantCulture);

Console.Write("Existing monthly debt payments: ");
decimal existingMonthlyDebtPayments = decimal.Parse(Console.ReadLine()!,
    CultureInfo.InvariantCulture);


// ==================== Financing Request ====================

Console.Write("Requested financing amount: ");
decimal requestedAmount = decimal.Parse(Console.ReadLine()!,
    CultureInfo.InvariantCulture);

Console.Write("Duration in months: ");
int durationInMonths = int.Parse(Console.ReadLine()!,
    CultureInfo.InvariantCulture);

Console.Write("Annual interest rate (%): ");
decimal annualInterestRate = decimal.Parse(Console.ReadLine()!,
    CultureInfo.InvariantCulture);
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
    
// ==================== Customer Data Validation ====================

/* Validate national ID */
bool isNationalIdValid = nationalId.Length == 14;

foreach (char digit in nationalId)
{
    if (digit < '0' || digit > '9')
    {
        isNationalIdValid = false;
        break;
    }
}

if (!isNationalIdValid)
{
    Console.WriteLine("Error: National identification number must contain exactly 14 digits.");
    return;
}

/* Validate customer dates */
if (dateOfBirth > applicationDate)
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

/* Validate income and expenses */
if (monthlyNetIncome <= 0)
{
    Console.WriteLine("Error: Monthly net income must be greater than zero.");
    return;
}

if (monthlyLivingExpenses < 0)
{
    Console.WriteLine("Error: Monthly living expenses cannot be negative.");
    return;
}

if (existingMonthlyDebtPayments < 0)
{
    Console.WriteLine("Error: Existing monthly debt payments cannot be negative.");
    return;
}

/* Validate financing request */
if (requestedAmount <= 0)
{
    Console.WriteLine("Error: Requested financing amount must be greater than zero.");
    return;
}

if (durationInMonths <= 0)
{
    Console.WriteLine("Error: Financing duration must be greater than zero.");
    return;
}

if (annualInterestRate < 0)
{
    Console.WriteLine("Error: Annual interest rate cannot be negative.");
    return;
}
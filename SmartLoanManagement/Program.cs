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

// ==================== Customer Data Normalization ====================


fullName = CultureInfo.InvariantCulture.TextInfo.ToTitleCase(fullName.Trim().ToLowerInvariant());
email = email.Trim().ToLowerInvariant();

string emailProvider = email.Substring(email.IndexOf('@') + 1);
string lastFourDigits = nationalId.Substring(nationalId.Length - 4);
string maskedNationalId = "**********" + lastFourDigits;

string customerReference = $"LN-{applicationDate.ToString(
    "yyyyMMdd",
    CultureInfo.InvariantCulture
    )}-{lastFourDigits}";

// ==================== Age Calculation ====================

int age = applicationDate.Year - dateOfBirth.Year;

if (applicationDate.Month < dateOfBirth.Month || 
   (applicationDate.Month == dateOfBirth.Month &&
    applicationDate.Day < dateOfBirth.Day ) )
{
    age--;
}

// ==================== Employment Duration ====================

int employmentMonths =
    (applicationDate.Year - employmentStartDate.Year) * 12
    + applicationDate.Month - employmentStartDate.Month;

if (applicationDate.Day < employmentStartDate.Day)
{
    employmentMonths--;
}

// ==================== Financing Rates ====================

decimal annualRate = annualInterestRate / 100m;
decimal monthlyRate = annualRate / 12m;

// ==================== Flat Interest Plan ====================

decimal flatTotalInterest = Math.Round(
    requestedAmount * annualRate * durationInMonths / 12m,
    2, MidpointRounding.AwayFromZero);

decimal flatTotalRepayment = Math.Round(
    requestedAmount + flatTotalInterest,
    2, MidpointRounding.AwayFromZero);

decimal flatMonthlyInstallment = Math.Round(
    flatTotalRepayment / durationInMonths,
    2, MidpointRounding.AwayFromZero);

// Reducing Balance Plan
decimal reducingMonthlyInstallment;

if (monthlyRate == 0)
{
    reducingMonthlyInstallment =
        requestedAmount / durationInMonths;
}
else
{
    decimal growthFactor = (decimal)Math.Pow(
        (double)(1m + monthlyRate),
        durationInMonths);

    reducingMonthlyInstallment =
        requestedAmount * monthlyRate * growthFactor
        / (growthFactor - 1m);
}

reducingMonthlyInstallment = Math.Round(
    reducingMonthlyInstallment,
    2, MidpointRounding.AwayFromZero);

// ==================== Reducing Balance Plan ====================


decimal reducingTotalInterest = 0m;
decimal remainingBalance = requestedAmount;

for (int month = 1; month <= durationInMonths; month++)
{
    decimal monthlyInterest = Math.Round(
        remainingBalance * monthlyRate,
        2, MidpointRounding.AwayFromZero);

    decimal payment = reducingMonthlyInstallment;

    if (month == durationInMonths)
    {
        payment = remainingBalance + monthlyInterest;
    }

    decimal principal = payment - monthlyInterest;

    remainingBalance -= principal;

    reducingTotalInterest += monthlyInterest;
}

decimal reducingTotalRepayment = Math.Round(
    requestedAmount + reducingTotalInterest,
    2, MidpointRounding.AwayFromZero);

// ==================== Financing Plans Comparison ====================

decimal monthlyInstallmentDifference = Math.Abs(
    flatMonthlyInstallment - reducingMonthlyInstallment);

decimal totalInterestDifference = Math.Abs(
    flatTotalInterest - reducingTotalInterest);

decimal totalRepaymentDifference = Math.Abs(
    flatTotalRepayment - reducingTotalRepayment);

string lowerCostPlan;

if (flatTotalRepayment < reducingTotalRepayment)
{
    lowerCostPlan = "Flat Interest";
}
else if (reducingTotalRepayment < flatTotalRepayment)
{
    lowerCostPlan = "Reducing Balance";
}
else
{
    lowerCostPlan = "Both plans cost the same";
}

// ==================== Financial Position Before Financing ====================

decimal disposableIncomeBeforeFinancing =
    monthlyNetIncome
    - monthlyLivingExpenses
    - existingMonthlyDebtPayments;

decimal currentDebtToIncomeRatio =
    existingMonthlyDebtPayments / monthlyNetIncome * 100m;
    
// ==================== Financial Position After Financing ====================

decimal totalMonthlyDebtAfterFinancing =
    existingMonthlyDebtPayments + reducingMonthlyInstallment;

decimal updatedDebtToIncomeRatio =
    totalMonthlyDebtAfterFinancing / monthlyNetIncome * 100m;

decimal remainingMonthlyIncome =
    monthlyNetIncome
    - monthlyLivingExpenses
    - totalMonthlyDebtAfterFinancing;
    
    
// ==================== Eligibility Policies ====================

const int minCustomerAge = 21;
const int maxCustomerAge = 60;

const decimal minMonthlyNetIncome = 5000m;
const int minEmploymentMonths = 6;

const int minFinancingDuration = 6;
const int maxFinancingDuration = 60;

const decimal maxRequestedAmount = 500000m;
const decimal maxDebtToIncomeRatio = 40m;
const decimal minRemainingMonthlyIncome = 2000m;

// Evaluate eligibility policies

bool isAgeEligible =
    age >= minCustomerAge &&
    age <= maxCustomerAge;

bool isIncomeEligible =
    monthlyNetIncome >= minMonthlyNetIncome;

bool isEmploymentEligible =
    employmentMonths >= minEmploymentMonths;

bool isDurationEligible =
    durationInMonths >= minFinancingDuration &&
    durationInMonths <= maxFinancingDuration;

bool isAmountEligible =
    requestedAmount <= maxRequestedAmount;

bool isDebtToIncomeEligible =
    updatedDebtToIncomeRatio <= maxDebtToIncomeRatio;

bool isRemainingIncomeEligible =
    remainingMonthlyIncome >= minRemainingMonthlyIncome;
    
// ==================== Application Decision ====================

bool isApproved =
    isAgeEligible &&
    isIncomeEligible &&
    isEmploymentEligible &&
    isDurationEligible &&
    isAmountEligible &&
    isDebtToIncomeEligible &&
    isRemainingIncomeEligible;

string applicationDecision = isApproved ? "APPROVED" : "REJECTED";

// ==================== Rejection Reasons ====================

string rejectionReasons = string.Empty;

if (!isAgeEligible)
{
    rejectionReasons += "Customer age must be between 21 and 60 years.\n";
}

if (!isIncomeEligible)
{
    rejectionReasons += "Monthly net income must be at least 5,000.00 EGP.\n";
}

if (!isEmploymentEligible)
{
    rejectionReasons += "Employment duration must be at least 6 completed months.\n";
}

if (!isDurationEligible)
{
    rejectionReasons += "Financing duration must be between 6 and 60 months.\n";
}

if (!isAmountEligible)
{
    rejectionReasons += "Requested financing amount must not exceed 500,000.00 EGP.\n";
}

if (!isDebtToIncomeEligible)
{
    rejectionReasons += "Updated debt-to-income ratio must not exceed 40.00%.\n";
}

if (!isRemainingIncomeEligible)
{
    rejectionReasons += "Remaining monthly income must be at least 2,000.00 EGP.\n";
}

rejectionReasons = rejectionReasons.TrimEnd();

// ==================== Risk Level Classification ====================

const decimal lowRiskMaxRatio = 20m;
const decimal mediumRiskMaxRatio = 30m;

string riskLevel;

if (updatedDebtToIncomeRatio <= lowRiskMaxRatio)
{
    riskLevel = "Low Risk";
}
else if (updatedDebtToIncomeRatio <= mediumRiskMaxRatio)
{
    riskLevel = "Medium Risk";
}
else if (updatedDebtToIncomeRatio <= maxDebtToIncomeRatio)
{
    riskLevel = "High Risk";
}
else
{
    riskLevel = "Unacceptable Risk";
}

// ==================== Payment Dates Calculation ====================

DateTime firstPaymentDate = default;
DateTime finalPaymentDate = default;

if (isApproved)
{
    firstPaymentDate = applicationDate.AddMonths(1);

    finalPaymentDate =
        applicationDate.AddMonths(durationInMonths);
}

// ==================== Monthly Repayment Schedule ====================

string repaymentSchedule = string.Empty;

if (isApproved)
{
    decimal openingBalance = requestedAmount;

    for (int month = 1; month <= durationInMonths; month++)
    {
        DateTime dueDate = applicationDate.AddMonths(month);

        decimal interest = Math.Round(
            openingBalance * monthlyRate,
            2, MidpointRounding.AwayFromZero);

        decimal payment = reducingMonthlyInstallment;

        if (month == durationInMonths)
        {
            payment = openingBalance + interest;
        }

        decimal principal = payment - interest;

        decimal closingBalance = openingBalance - principal;

        repaymentSchedule += FormattableString.Invariant(
            $"{month,3} {dueDate:dd/MM/yyyy} {openingBalance,18:N2} {payment,12:N2} {interest,12:N2} {principal,12:N2} {closingBalance,18:N2}\n");

        openingBalance = closingBalance;
    }
}

repaymentSchedule = repaymentSchedule.TrimEnd();

// ==================== Final Financing Report ====================

string reportBorder = new string('=', 100);
string sectionSeparator = new string('-', 100);

Console.WriteLine();
Console.WriteLine(reportBorder);
Console.WriteLine("             SMART LOAN MANAGEMENT SYSTEM - FINANCING REPORT");
Console.WriteLine(reportBorder);

Console.WriteLine($"{"Customer Reference",-40}: {customerReference}");
Console.WriteLine($"{"Application Date",-40}: {applicationDate:dd/MM/yyyy}");

// ==================== Customer Profile Report ====================

Console.WriteLine(sectionSeparator);
Console.WriteLine("CUSTOMER PROFILE");

Console.WriteLine($"{"Full Name",-40}: {fullName}");
Console.WriteLine($"{"National ID",-40}: {maskedNationalId}");
Console.WriteLine($"{"Email",-40}: {email}");
Console.WriteLine($"{"Email Provider",-40}: {emailProvider}");
Console.WriteLine($"{"Date of Birth",-40}: {dateOfBirth:dd/MM/yyyy}");
Console.WriteLine($"{"Age",-40}: {age} years");
Console.WriteLine($"{"Employment Start Date",-40}: {employmentStartDate:dd/MM/yyyy}");
Console.WriteLine($"{"Employment Duration",-40}: {employmentMonths} months");

// ==================== Requested Financing Report ====================

Console.WriteLine(sectionSeparator);
Console.WriteLine("REQUESTED FINANCING");

Console.WriteLine(FormattableString.Invariant(
    $"{"Financing Amount",-40}: {requestedAmount:N2} EGP"));

Console.WriteLine($"{"Financing Duration",-40}: {durationInMonths} months");

Console.WriteLine(FormattableString.Invariant(
    $"{"Annual Interest Rate",-40}: {annualInterestRate:F2}%"));
    
// ==================== Financial Position Report ====================

Console.WriteLine(sectionSeparator);
Console.WriteLine("FINANCIAL POSITION");

Console.WriteLine(FormattableString.Invariant(
    $"{"Monthly Net Income",-40}: {monthlyNetIncome:N2} EGP"));

Console.WriteLine(FormattableString.Invariant(
    $"{"Monthly Living Expenses",-40}: {monthlyLivingExpenses:N2} EGP"));

Console.WriteLine(FormattableString.Invariant(
    $"{"Existing Monthly Debt Payments",-40}: {existingMonthlyDebtPayments:N2} EGP"));

Console.WriteLine(FormattableString.Invariant(
    $"{"Disposable Income Before Financing",-40}: {disposableIncomeBeforeFinancing:N2} EGP"));

Console.WriteLine(FormattableString.Invariant(
    $"{"Current Debt-to-Income Ratio",-40}: {currentDebtToIncomeRatio:F2}%"));

Console.WriteLine(FormattableString.Invariant(
    $"{"Total Monthly Debt After Financing",-40}: {totalMonthlyDebtAfterFinancing:N2} EGP"));

Console.WriteLine(FormattableString.Invariant(
    $"{"Updated Debt-to-Income Ratio",-40}: {updatedDebtToIncomeRatio:F2}%"));

Console.WriteLine(FormattableString.Invariant(
    $"{"Remaining Monthly Income",-40}: {remainingMonthlyIncome:N2} EGP"));
    
// ==================== Financing Plans Comparison Report ====================

Console.WriteLine(sectionSeparator);
Console.WriteLine("FINANCING PLANS COMPARISON");

Console.WriteLine(
    $"{"EGP",-30}{"Flat Interest",20}{"Reducing Balance",25}{"Difference",20}");

Console.WriteLine(FormattableString.Invariant(
    $"{"Monthly Installment",-30}{flatMonthlyInstallment,20:N2}{reducingMonthlyInstallment,25:N2}{monthlyInstallmentDifference,20:N2}"));

Console.WriteLine(FormattableString.Invariant(
    $"{"Total Interest",-30}{flatTotalInterest,20:N2}{reducingTotalInterest,25:N2}{totalInterestDifference,20:N2}"));

Console.WriteLine(FormattableString.Invariant(
    $"{"Total Repayment",-30}{flatTotalRepayment,20:N2}{reducingTotalRepayment,25:N2}{totalRepaymentDifference,20:N2}"));

Console.WriteLine();
Console.WriteLine($"{"Lower Total Cost",-40}: {lowerCostPlan}");

// ==================== Risk and Eligibility Report ====================

Console.WriteLine(sectionSeparator);
Console.WriteLine("RISK AND ELIGIBILITY");

Console.WriteLine($"{"Risk Classification",-40}: {riskLevel}");
Console.WriteLine($"{"Application Decision",-40}: {applicationDecision}");

if (isApproved)
{
    Console.WriteLine(FormattableString.Invariant(
        $"{"First Payment Date",-40}: {firstPaymentDate:dd/MM/yyyy}"));

    Console.WriteLine(FormattableString.Invariant(
        $"{"Final Payment Date",-40}: {finalPaymentDate:dd/MM/yyyy}"));

    // ==================== Repayment Schedule Report ====================

    Console.WriteLine(sectionSeparator);
    Console.WriteLine("MONTHLY REPAYMENT SCHEDULE (REDUCING BALANCE, EGP)");

    Console.WriteLine(
        $"{"No.",3} {"Due Date",-10} {"Opening Balance",18} {"Payment",12} {"Interest",12} {"Principal",12} {"Closing Balance",18}");

    Console.WriteLine(repaymentSchedule);
}
else
{
    Console.WriteLine();
    Console.WriteLine("REJECTION REASONS");

    Console.WriteLine(rejectionReasons);
}

Console.WriteLine(reportBorder);

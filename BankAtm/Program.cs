
// I made "correctPin" as string because it doesn't change 
const string correctPin = "1234";
const int maxAttempts = 3;

int remainingAttempts = maxAttempts;
bool isAuthenticated = false;

while (remainingAttempts > 0)
{
    Console.Write("Enter PIN: ");
    string? enteredPin = Console.ReadLine();

    if (enteredPin == correctPin)
    {
        isAuthenticated = true;
        break;
    }

    remainingAttempts--;

    Console.WriteLine(
        $"Wrong PIN. Attempts left: {remainingAttempts}");
}

if (!isAuthenticated)
{
    Console.WriteLine("Access blocked.");
    return;
}

// ==================== Account ====================
const decimal openingBalance = 15000m;
decimal balance = openingBalance;

// ==================== Withdrawal ====================
const decimal minWithdrawal = 100m;
const decimal maxWithdrawal = 5000m;
const decimal dailyWithdrawalLimit = 10000m;
const int maxWithdrawalAttempts = 3;

decimal totalWithdrawn = 0m;

// ==================== Deposit ====================
const decimal maxDepositLimit = 20000m;
const int maxDepositAttempts = 3;

decimal totalDeposited = 0m;

// ==================== ATM Inventory ====================
const int denomination200 = 200;
const int denomination100 = 100;

int availableNotes200 = 20;
int availableNotes100 = 30;

// ==================== Session ====================
bool isSessionActive = true;

while (isSessionActive)
{
    Console.WriteLine("\n===== ATM SERVICES =====");
    Console.WriteLine("1. Check Balance");
    Console.WriteLine("2. Withdraw Cash");
    Console.WriteLine("3. Deposit Cash");
    Console.WriteLine("4. Exit");

    Console.Write("Choose: ");
    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            Console.WriteLine($"Current balance: {balance:N2} EGP");
            break;

        case "2":
        {
            int withdrawalAttempts = maxWithdrawalAttempts;

            Console.WriteLine("\n===== CASH WITHDRAWAL =====");
            Console.WriteLine("Enter 0 to cancel the withdrawal.");

            while (withdrawalAttempts > 0)
            {
                Console.Write("Amount to withdraw: ");
                string? input = Console.ReadLine();

                string errorMessage = "";

                if (!decimal.TryParse(input, out decimal amount))
                {
                    errorMessage = "Invalid withdrawal amount.";
                }
                else if (amount == 0)
                {
                    Console.WriteLine("Withdrawal cancelled.");
                    break;
                }
                else if (amount < minWithdrawal)
                {
                    errorMessage = $"Minimum withdrawal is {minWithdrawal:N2} EGP.";
                }
                else if (amount > maxWithdrawal)
                {
                    errorMessage = $"Maximum withdrawal is {maxWithdrawal:N2} EGP.";
                }
                else if (amount % denomination100 != 0)
                {
                    errorMessage = "Withdrawal amount must be a multiple of 100 EGP.";
                }
                else if (amount > balance)
                {
                    errorMessage = "Insufficient balance.";
                }
                else if (amount > dailyWithdrawalLimit - totalWithdrawn)
                {
                    errorMessage = "Daily withdrawal limit exceeded.";
                }
                else
                {
                    decimal availableCash = availableNotes200 * denomination200 +
                                            availableNotes100 * denomination100;
                    
                    int requiredNotes200 = Math.Min( (int)(amount / denomination200), availableNotes200);
                    decimal remainingAmount = amount - requiredNotes200 * denomination200;
                    int requiredNotes100 = (int)(remainingAmount / denomination100);
                    
                    if (amount > availableCash)
                    {
                        errorMessage =
                            $"Insufficient ATM cash. " +
                            $"Available cash: {availableCash:N2} EGP.";
                    }
                    else if (requiredNotes100 > availableNotes100)
                    {
                        errorMessage =
                            $"ATM cannot dispense the exact amount. " +
                            $"Required 100 EGP notes: {requiredNotes100}, " +
                            $"Available: {availableNotes100}.";
                    }
                    else
                    {
                        balance -= amount;
                        totalWithdrawn += amount;

                        availableNotes200 -= requiredNotes200;
                        availableNotes100 -= requiredNotes100;

                        Console.WriteLine("\nWithdrawal successful!");
                        Console.WriteLine($"Withdrawn amount: {amount:N2} EGP");

                        Console.WriteLine("\nDispensed banknotes:");
                        Console.WriteLine($"200 EGP notes: {requiredNotes200}");
                        Console.WriteLine($"100 EGP notes: {requiredNotes100}");

                        Console.WriteLine($"\nRemaining balance: {balance:N2} EGP");
                        Console.WriteLine($"Total withdrawn today: {totalWithdrawn:N2} EGP");
                        Console.WriteLine($"Remaining daily withdrawal limit: " + $"{dailyWithdrawalLimit - totalWithdrawn:N2} EGP");

                        break;
                    }
                }

                withdrawalAttempts--;

                Console.WriteLine(errorMessage);
                Console.WriteLine($"Attempts left: {withdrawalAttempts}");

                if (withdrawalAttempts == 0)
                {
                    Console.WriteLine("Maximum attempts reached. Returning to main menu.");
                }
            }

            break;
        }
        
        case "3":
        {
            int depositAttempts = maxDepositAttempts;

            Console.WriteLine("\n===== CASH DEPOSIT =====");
            Console.WriteLine("Enter 0 to cancel the deposit.");

            while (depositAttempts > 0)
            {
                Console.Write("How many banknotes do you have? ");

                if (!int.TryParse(Console.ReadLine(), out int banknoteCount)
                    || banknoteCount < 0)
                {
                    depositAttempts--;

                    Console.WriteLine("Invalid number of banknotes.");
                    Console.WriteLine($"Attempts left: {depositAttempts}");

                    continue;
                }

                if (banknoteCount == 0)
                {
                    Console.WriteLine("Deposit cancelled.");
                    break;
                }

                decimal acceptedTotal = 0m;

                int acceptedNotes200 = 0;
                int acceptedNotes100 = 0;

                for (int i = 0; i < banknoteCount; i++)
                {
                    Console.Write($"Insert banknote {i + 1}/{banknoteCount}: ");

                    if (!int.TryParse(Console.ReadLine(), out int banknote))
                    {
                        Console.WriteLine("Rejected: Invalid banknote input.");
                        continue;
                    }

                    if (banknote != denomination100 &&
                        banknote != denomination200)
                    {
                        Console.WriteLine(
                            "Rejected: Only 100 and 200 EGP notes are accepted.");

                        continue;
                    }

                    if (acceptedTotal + banknote > maxDepositLimit)
                    {
                        Console.WriteLine(
                            $"Rejected: This banknote would exceed the " +
                            $"deposit limit of {maxDepositLimit:N2} EGP.");

                        Console.WriteLine(
                            $"Remaining deposit capacity: " +
                            $"{maxDepositLimit - acceptedTotal:N2} EGP.");

                        Console.WriteLine(
                            "Deposit limit exceeded. Stopping banknote intake.");

                        break;
                    }
                    
                    if (banknote == denomination200)
                    {
                        acceptedNotes200++;
                    }
                    else
                    {
                        acceptedNotes100++;
                    }

                    acceptedTotal += banknote;

                    Console.WriteLine($"Accepted: {banknote} EGP");
                }

                Console.WriteLine($"\nAccepted total: {acceptedTotal:N2} EGP");

                if (acceptedTotal == 0)
                {
                    Console.WriteLine("No deposit was made.");
                }
                else
                {
                    balance += acceptedTotal;
                    totalDeposited += acceptedTotal;

                    availableNotes200 += acceptedNotes200;
                    availableNotes100 += acceptedNotes100;

                    Console.WriteLine("Deposit successful!");

                    Console.WriteLine("\nDeposited banknotes:");
                    Console.WriteLine($"200 EGP notes: {acceptedNotes200}");
                    Console.WriteLine($"100 EGP notes: {acceptedNotes100}");

                    Console.WriteLine($"\nCurrent balance: {balance:N2} EGP");
                    Console.WriteLine($"Total deposited: {totalDeposited:N2} EGP");
                }

                break;
            }

            if (depositAttempts == 0)
            {
                Console.WriteLine(
                    "Maximum attempts reached. Returning to main menu.");
            }

            break;
        }

        case "4":
            isSessionActive = false;
            Console.WriteLine("Thank you for using our ATM.");
            break;

        default:
            Console.WriteLine("Invalid choice. Please try again.");
            break;
    }
}

// ==================== Session Summary ====================

Console.WriteLine("\n===== SESSION SUMMARY =====");

Console.WriteLine($"Opening balance : {openingBalance:N2} EGP");
Console.WriteLine($"Total withdrawn : {totalWithdrawn:N2} EGP");
Console.WriteLine($"Total deposited : {totalDeposited:N2} EGP");
Console.WriteLine($"Final balance   : {balance:N2} EGP");

string balanceStatus;

if (balance > openingBalance)
{
    balanceStatus = "Increased";
}
else if (balance < openingBalance)
{
    balanceStatus = "Decreased";
}
else
{
    balanceStatus = "Unchanged";
}

Console.WriteLine($"Balance status  : {balanceStatus}");
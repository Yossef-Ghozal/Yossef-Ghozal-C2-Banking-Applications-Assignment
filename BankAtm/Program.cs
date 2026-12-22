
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

const decimal openingBalance = 15000m;
const decimal minWithdrawal = 100m;
const decimal maxWithdrawal = 5000m;
const decimal dailyWithdrawalLimit = 10000m;
const int maxWithdrawalAttempts = 3;

decimal balance = openingBalance;
decimal totalWithdrawn = 0m;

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
                    errorMessage =
                        $"Minimum withdrawal is {minWithdrawal:N2} EGP.";
                }
                else if (amount > maxWithdrawal)
                {
                    errorMessage =
                        $"Maximum withdrawal is {maxWithdrawal:N2} EGP.";
                }
                else if (amount % 100m != 0)
                {
                    errorMessage =
                        "Withdrawal amount must be a multiple of 100 EGP.";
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
                    Console.WriteLine("Withdrawal amount validated.");
                    break;
                }

                withdrawalAttempts--;

                Console.WriteLine(errorMessage);
                Console.WriteLine($"Attempts left: {withdrawalAttempts}");

                if (withdrawalAttempts == 0)
                {
                    Console.WriteLine(
                        "Maximum attempts reached. Returning to main menu.");
                }
            }

            break;
        }
        case "3":
            Console.WriteLine("Deposit service is not implemented yet.");
            break;

        case "4":
            isSessionActive = false;
            Console.WriteLine("Thank you for using our ATM.");
            break;

        default:
            Console.WriteLine("Invalid choice. Please try again.");
            break;
    }
}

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
decimal balance = openingBalance;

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
            Console.WriteLine("Withdrawal service is not implemented yet.");
            break;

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
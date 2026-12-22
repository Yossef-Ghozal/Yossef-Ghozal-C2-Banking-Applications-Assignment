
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

Console.WriteLine("Authentication successful!");
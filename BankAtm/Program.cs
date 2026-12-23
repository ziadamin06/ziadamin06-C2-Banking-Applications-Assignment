const string pin = "1234";
const int attempts = 3;

int remainingAttempts = attempts;
bool isAuthenticated = false;

Console.WriteLine("Welcome to the ATM!");

while (remainingAttempts > 0)
{
    Console.Write("Please enter your PIN: ");
    string? inputPin = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(inputPin))
    {
        Console.WriteLine("PIN cannot be empty. Please try again.");
        continue;
    }


    if (inputPin == pin)
    {
        isAuthenticated = true;
        Console.WriteLine("PIN accepted. You are now logged in.");
        break;
    }
    
    remainingAttempts--;

    Console.WriteLine($"Incorrect PIN. You have {remainingAttempts} attempts remaining.");
}

if (!isAuthenticated)
{
    Console.WriteLine("You have exceeded the maximum number of attempts. Your account is locked.");
    return;
}

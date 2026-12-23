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

const decimal openingBalance = 15000m;
decimal balance = openingBalance;

bool isRunning = true;

while (isRunning)
{
    Console.WriteLine("\n===== ATM Main Menu =====");
    Console.WriteLine("1. Check Balance");
    Console.WriteLine("2. Withdraw Cash");
    Console.WriteLine("3. Deposit Cash");
    Console.WriteLine("4. Exit");

    Console.Write("Choose an option: ");

    if (!int.TryParse(Console.ReadLine(), out int choice))
    {
        Console.WriteLine("Invalid input. Please enter a number.");
        continue;
    }

    switch (choice)
    {
        case 1:
            Console.WriteLine($"Current balance: {balance:N2} EGP");
            break;

        case 2:
            Console.WriteLine("Withdraw Cash");
            break;

        case 3:
            Console.WriteLine("Deposit Cash");
            break;

        case 4:
            isRunning = false;
            Console.WriteLine("Thank you for using the ATM!");
            break;

        default:
            Console.WriteLine("Invalid option. Please try again.");
            break;
    }
}

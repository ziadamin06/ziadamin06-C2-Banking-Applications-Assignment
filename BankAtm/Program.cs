const string pin = "1234";
const int attempts = 3;

int remainingAttempts = attempts;
bool isAuthenticated = false;

Console.WriteLine("Welcome to the ATM!");

while (remainingAttempts > 0)
{
    Console.Write("Please enter your PIN: ");
    string? inputPin = Console.ReadLine();

    if (inputPin == pin)
    {
        isAuthenticated = true;
        Console.WriteLine("PIN accepted. You are now logged in.");
        break;
    }

    if (string.IsNullOrWhiteSpace(inputPin))
    {
        Console.WriteLine("PIN cannot be empty.");
    }
    else
    {
        Console.WriteLine("Incorrect PIN.");
    }

    remainingAttempts--;

    Console.WriteLine($"You have {remainingAttempts} attempts remaining.");
}

if (!isAuthenticated)
{
    Console.WriteLine("You have exceeded the maximum number of attempts. Your account is locked.");
    return;
}

const decimal openingBalance = 15000m;
decimal balance = openingBalance;

const decimal minWithdrawal = 100m;
const decimal maxWithdrawal = 5000m;
const decimal dailyLimit = 10000m;

decimal totalWithdrawn = 0m;

const decimal maxDeposit = 20000m;
decimal totalDeposited = 0m;

int notes200 = 20;
int notes100 = 30;

bool isRunning = true;

while (isRunning)
{
    Console.WriteLine("\n===== ATM Main Menu =====");
    Console.WriteLine("1. Check Balance");
    Console.WriteLine("2. Withdraw Cash");
    Console.WriteLine("3. Deposit Cash");
    Console.WriteLine("4. Exit");

    Console.Write("Choose an option: ");

    string? input = Console.ReadLine();

    if (input == null)
    {
        Console.WriteLine("Input stream closed.");
        return;
    }

    if (!int.TryParse(input, out int choice))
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
            {
                Console.Write("Enter amount to withdraw: ");

                if (!decimal.TryParse(Console.ReadLine(), out decimal amount))
                {
                    Console.WriteLine("Invalid amount.");
                    break;
                }

                if (amount < minWithdrawal)
                {
                    Console.WriteLine("Minimum withdrawal is 100 EGP.");
                    break;
                }

                if (amount > maxWithdrawal)
                {
                    Console.WriteLine("Maximum withdrawal is 5000 EGP.");
                    break;
                }

                if (amount % 100 != 0)
                {
                    Console.WriteLine("Amount must be a multiple of 100.");
                    break;
                }

                if (amount > balance)
                {
                    Console.WriteLine("Insufficient balance.");
                    break;
                }

                if (amount > dailyLimit - totalWithdrawn)
                {
                    Console.WriteLine("Daily withdrawal limit exceeded.");
                    break;
                }

                int required200 = Math.Min((int)(amount / 200), notes200);

                decimal remainingAmount = amount - required200 * 200;

                int required100 = (int)(remainingAmount / 100);

                if (required100 > notes100)
                {
                    Console.WriteLine("ATM cannot provide the exact amount.");
                    break;
                }

                balance -= amount;
                totalWithdrawn += amount;

                notes200 -= required200;
                notes100 -= required100;

                Console.WriteLine("Withdrawal successful.");
                Console.WriteLine($"Take: {required200} x 200 EGP");
                Console.WriteLine($"Take: {required100} x 100 EGP");
                Console.WriteLine($"Current balance: {balance:N2} EGP");

                break;
            }
        case 3:
            {
                Console.Write("Enter number of banknotes: ");

                if (!int.TryParse(Console.ReadLine(), out int noteCount)
                    || noteCount <= 0)
                {
                    Console.WriteLine("Invalid number of banknotes.");
                    break;
                }

                decimal depositAmount = 0m;
                int accepted200 = 0;
                int accepted100 = 0;

                for (int i = 0; i < noteCount; i++)
                {
                    Console.Write($"Enter banknote {i + 1}: ");

                    if (!int.TryParse(Console.ReadLine(), out int note)
                        || (note != 100 && note != 200))
                    {
                        Console.WriteLine("Invalid banknote. Rejected.");
                        continue;
                    }

                    if (depositAmount + note > maxDeposit)
                    {
                        Console.WriteLine("Deposit limit exceeded.");
                        break;
                    }

                    depositAmount += note;

                    if (note == 200)
                    {
                        accepted200++;
                    }
                    else
                    {
                        accepted100++;
                    }

                    Console.WriteLine("Banknote accepted.");
                }

                if (depositAmount == 0)
                {
                    Console.WriteLine("No deposit was made.");
                    break;
                }

                Console.WriteLine($"Accepted total: {depositAmount:N2} EGP");

                balance += depositAmount;
                totalDeposited += depositAmount;

                notes200 += accepted200;
                notes100 += accepted100;

                Console.WriteLine("Deposit successful.");
                Console.WriteLine($"Current balance: {balance:N2} EGP");

                break;
            }
        case 4:
            isRunning = false;
            break;

        default:
            Console.WriteLine("Invalid option. Please try again.");
            break;
    }

}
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

Console.WriteLine("\n===== SESSION SUMMARY =====");

Console.WriteLine($"Opening balance : {openingBalance:N2} EGP");
Console.WriteLine($"Total withdrawn : {totalWithdrawn:N2} EGP");
Console.WriteLine($"Total deposited : {totalDeposited:N2} EGP");
Console.WriteLine($"Final balance   : {balance:N2} EGP");
Console.WriteLine($"Balance status  : {balanceStatus}");

Console.WriteLine("\nThank you for using the ATM!");
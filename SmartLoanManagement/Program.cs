using System.Globalization;

Console.Write("Application date (DD/MM/YYYY): ");
DateTime applicationDate = DateTime.ParseExact(
    Console.ReadLine()!,
    "dd/MM/yyyy",
    CultureInfo.InvariantCulture);

Console.Write("Full name: ");
string fullName = Console.ReadLine() ?? "";

Console.Write("National ID: ");
string nationalId = Console.ReadLine() ?? "";

Console.Write("Email: ");
string email = Console.ReadLine() ?? "";

Console.Write("Date of birth (DD/MM/YYYY): ");
DateTime dateOfBirth = DateTime.ParseExact(
    Console.ReadLine()!,
    "dd/MM/yyyy",
    CultureInfo.InvariantCulture);

Console.Write("Employment start date (DD/MM/YYYY): ");
DateTime employmentStartDate = DateTime.ParseExact(
    Console.ReadLine()!,
    "dd/MM/yyyy",
    CultureInfo.InvariantCulture);

Console.Write("Monthly net income: ");
decimal monthlyNetIncome = decimal.Parse(
    Console.ReadLine()!, CultureInfo.InvariantCulture);

Console.Write("Monthly living expenses: ");
decimal monthlyLivingExpenses = decimal.Parse(
    Console.ReadLine()!, CultureInfo.InvariantCulture);

Console.Write("Existing monthly debt payments: ");
decimal existingMonthlyDebt = decimal.Parse(
    Console.ReadLine()!, CultureInfo.InvariantCulture);

Console.Write("Requested financing amount: ");
decimal requestedAmount = decimal.Parse(
    Console.ReadLine()!, CultureInfo.InvariantCulture);

Console.Write("Financing duration in months: ");
int durationMonths = int.Parse(
    Console.ReadLine()!, CultureInfo.InvariantCulture);

Console.Write("Annual interest rate (%): ");
decimal annualInterestRate = decimal.Parse(
    Console.ReadLine()!, CultureInfo.InvariantCulture);

bool isValidNationalId = nationalId.Length == 14;

foreach (char digit in nationalId)
{
    if (digit < '0' || digit > '9')
    {
        isValidNationalId = false;
        break;
    }
}

if (!isValidNationalId)
{
    Console.WriteLine("Error: National identification number must contain exactly 14 digits.");
    return;
}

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

if (existingMonthlyDebt < 0)
{
    Console.WriteLine("Error: Existing monthly debt payments cannot be negative.");
    return;
}

if (requestedAmount <= 0)
{
    Console.WriteLine("Error: Requested financing amount must be greater than zero.");
    return;
}

if (durationMonths <= 0)
{
    Console.WriteLine("Error: Financing duration must be greater than zero.");
    return;
}

if (annualInterestRate < 0)
{
    Console.WriteLine("Error: Annual interest rate cannot be negative.");
    return;
}

fullName = CultureInfo.InvariantCulture.TextInfo.ToTitleCase(
    fullName.Trim().ToLowerInvariant());

email = email.Trim().ToLowerInvariant();

int atIndex = email.IndexOf('@');

string emailProvider = atIndex >= 0
    ? email.Substring(atIndex + 1)
    : "";

string lastFourDigits = nationalId.Substring(
    nationalId.Length - 4);

string maskedNationalId = new string('*', 10) + lastFourDigits;

string customerReference =
    $"LN-{applicationDate.ToString("yyyyMMdd", CultureInfo.InvariantCulture)}-{lastFourDigits}";

int age = applicationDate.Year - dateOfBirth.Year;

if (applicationDate.Month < dateOfBirth.Month ||
    (applicationDate.Month == dateOfBirth.Month &&
     applicationDate.Day < dateOfBirth.Day))
{
    age--;
}

int employmentMonths =
    (applicationDate.Year - employmentStartDate.Year) * 12
    + applicationDate.Month - employmentStartDate.Month;

if (applicationDate.Day < employmentStartDate.Day)
{
    employmentMonths--;
}

Console.WriteLine("\n===== CUSTOMER PROFILE =====");

Console.WriteLine($"Customer reference: {customerReference}");
Console.WriteLine($"Application date: {applicationDate:dd/MM/yyyy}");
Console.WriteLine($"Full name: {fullName}");
Console.WriteLine($"National ID: {maskedNationalId}");
Console.WriteLine($"Email: {email}");
Console.WriteLine($"Email provider: {emailProvider}");
Console.WriteLine($"Date of birth: {dateOfBirth:dd/MM/yyyy}");
Console.WriteLine($"Age: {age} years");
Console.WriteLine($"Employment start date: {employmentStartDate:dd/MM/yyyy}");
Console.WriteLine($"Employment duration: {employmentMonths} months");

decimal monthlyInterestRate = annualInterestRate / 100m / 12m;

decimal reducingInstallment;

if (monthlyInterestRate == 0)
{
    reducingInstallment = requestedAmount / durationMonths;
}
else
{
    decimal factor = (decimal)Math.Pow(
        (double)(1m + monthlyInterestRate),
        durationMonths);

    reducingInstallment =
        requestedAmount * monthlyInterestRate * factor
        / (factor - 1m);
}

reducingInstallment = Math.Round(
    reducingInstallment, 2, MidpointRounding.AwayFromZero);

decimal disposableIncome =
    monthlyNetIncome - monthlyLivingExpenses - existingMonthlyDebt;

decimal currentDebtRatio =
    existingMonthlyDebt / monthlyNetIncome * 100m;

decimal totalMonthlyDebt =
    existingMonthlyDebt + reducingInstallment;

decimal updatedDebtRatio =
    totalMonthlyDebt / monthlyNetIncome * 100m;

decimal remainingIncome =
    monthlyNetIncome - monthlyLivingExpenses - totalMonthlyDebt;

Console.WriteLine("\n===== FINANCIAL ASSESSMENT =====");

Console.WriteLine($"Disposable income: {disposableIncome:N2} EGP");
Console.WriteLine($"Current debt ratio: {currentDebtRatio:F2}%");
Console.WriteLine($"Total monthly debt: {totalMonthlyDebt:N2} EGP");
Console.WriteLine($"Updated debt ratio: {updatedDebtRatio:F2}%");
Console.WriteLine($"Remaining income: {remainingIncome:N2} EGP");

decimal annualRate = annualInterestRate / 100m;

// Flat interest plan
decimal flatTotalInterest = Math.Round(
    requestedAmount * annualRate * durationMonths / 12m,
    2, MidpointRounding.AwayFromZero);

decimal flatTotalRepayment =
    requestedAmount + flatTotalInterest;

decimal flatInstallment = Math.Round(
    flatTotalRepayment / durationMonths,
    2, MidpointRounding.AwayFromZero);

decimal reducingTotalInterest = 0m;
decimal outstandingBalance = requestedAmount;

for (int month = 1; month <= durationMonths; month++)
{
    decimal interest = Math.Round(
        outstandingBalance * monthlyInterestRate,
        2, MidpointRounding.AwayFromZero);

    decimal payment = reducingInstallment;

    if (month == durationMonths)
    {
        payment = outstandingBalance + interest;
    }

    decimal principal = payment - interest;

    outstandingBalance -= principal;
    reducingTotalInterest += interest;
}

decimal reducingTotalRepayment =
    requestedAmount + reducingTotalInterest;

decimal installmentDifference =
    Math.Abs(flatInstallment - reducingInstallment);

decimal interestDifference =
    Math.Abs(flatTotalInterest - reducingTotalInterest);

decimal repaymentDifference =
    Math.Abs(flatTotalRepayment - reducingTotalRepayment);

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

Console.WriteLine("\n===== FINANCING PLANS COMPARISON =====");

Console.WriteLine("\nFlat Interest Plan");
Console.WriteLine($"Monthly installment: {flatInstallment:N2} EGP");
Console.WriteLine($"Total interest: {flatTotalInterest:N2} EGP");
Console.WriteLine($"Total repayment: {flatTotalRepayment:N2} EGP");

Console.WriteLine("\nReducing Balance Plan");
Console.WriteLine($"Monthly installment: {reducingInstallment:N2} EGP");
Console.WriteLine($"Total interest: {reducingTotalInterest:N2} EGP");
Console.WriteLine($"Total repayment: {reducingTotalRepayment:N2} EGP");

Console.WriteLine("\nDifferences");
Console.WriteLine($"Monthly installment difference: {installmentDifference:N2} EGP");
Console.WriteLine($"Total interest difference: {interestDifference:N2} EGP");
Console.WriteLine($"Total repayment difference: {repaymentDifference:N2} EGP");

Console.WriteLine($"\nLower total cost: {lowerCostPlan}");

bool isApproved = true;
string rejectionReasons = "";

if (age < 21 || age > 60)
{
    isApproved = false;
    rejectionReasons += "Customer age must be between 21 and 60 years.\n";
}

if (monthlyNetIncome < 5000m)
{
    isApproved = false;
    rejectionReasons += "Monthly net income must be at least 5,000.00 EGP.\n";
}

if (employmentMonths < 6)
{
    isApproved = false;
    rejectionReasons += "Employment duration must be at least 6 completed months.\n";
}

if (durationMonths < 6 || durationMonths > 60)
{
    isApproved = false;
    rejectionReasons += "Financing duration must be between 6 and 60 months.\n";
}

if (requestedAmount > 500000m)
{
    isApproved = false;
    rejectionReasons += "Requested financing amount must not exceed 500,000.00 EGP.\n";
}

if (updatedDebtRatio > 40m)
{
    isApproved = false;
    rejectionReasons += "Updated debt-to-income ratio must not exceed 40.00%.\n";
}

if (remainingIncome < 2000m)
{
    isApproved = false;
    rejectionReasons += "Remaining monthly income must be at least 2,000.00 EGP.\n";
}

string riskLevel;

if (updatedDebtRatio <= 20m)
{
    riskLevel = "Low Risk";
}
else if (updatedDebtRatio <= 30m)
{
    riskLevel = "Medium Risk";
}
else if (updatedDebtRatio <= 40m)
{
    riskLevel = "High Risk";
}
else
{
    riskLevel = "Unacceptable Risk";
}

Console.WriteLine("\n===== RISK AND ELIGIBILITY =====");

Console.WriteLine($"Risk classification: {riskLevel}");

if (isApproved)
{
    Console.WriteLine("Application decision: APPROVED");
}
else
{
    Console.WriteLine("Application decision: REJECTED");

    Console.WriteLine("\nRejection reasons:");
    Console.WriteLine(rejectionReasons.TrimEnd());
}

if (isApproved)
{
    DateTime firstPaymentDate = applicationDate.AddMonths(1);

    DateTime finalPaymentDate =
        applicationDate.AddMonths(durationMonths);

    Console.WriteLine($"First payment date: {firstPaymentDate:dd/MM/yyyy}");
    Console.WriteLine($"Final payment date: {finalPaymentDate:dd/MM/yyyy}");

    Console.WriteLine("\n===== MONTHLY REPAYMENT SCHEDULE =====");

    Console.WriteLine(
        $"{"No.",-5} {"Due Date",-12} {"Opening",15} {"Payment",12} {"Interest",12} {"Principal",12} {"Closing",15}");

    decimal scheduleBalance = requestedAmount;

    for (int month = 1; month <= durationMonths; month++)
    {
        DateTime dueDate = applicationDate.AddMonths(month);

        decimal opening = scheduleBalance;

        decimal interest = Math.Round(
            opening * monthlyInterestRate,
            2, MidpointRounding.AwayFromZero);

        decimal payment = reducingInstallment;

        if (month == durationMonths)
        {
            payment = opening + interest;
        }

        decimal principal = payment - interest;

        scheduleBalance = opening - principal;

        Console.WriteLine(
            $"{month,-5} {dueDate,-12:dd/MM/yyyy} {opening,15:N2} {payment,12:N2} {interest,12:N2} {principal,12:N2} {scheduleBalance,15:N2}");
    }
}
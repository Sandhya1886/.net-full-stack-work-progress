
using System;
using System.Collections.Generic;

class Transaction
{
    public int TransactionId;
    public string TransactionType;
    public decimal Amount;
    public DateTime TransactionDate;
    public decimal RemainingBalance;

    public Transaction(int id, string type, decimal amount, decimal balance)
    {
        TransactionId = id;
        TransactionType = type;
        Amount = amount;
        TransactionDate = DateTime.Now;
        RemainingBalance = balance;
    }
}

class BankAccount
{
    // Instance Variables
    public long accountNumber;
    public string accountHolderName = "";
    public decimal balance;
    public string accountType = "";
    public int age;
    public char gender;
    public bool isActive;
    public int pin;

    // Static Variables
    public static string bankName = "ABC Bank";
    public static int totalAccounts = 0;
    public static int totalTransactions = 0;

    // Constant and Readonly
    public const decimal MINIMUM_BALANCE = 500;
    public const decimal MAXIMUM_WITHDRAWAL = 25000;
    public readonly DateTime accountCreatedDate = DateTime.Now;

    public List<Transaction> transactions = new List<Transaction>();

    public BankAccount()
    {
        totalAccounts++;
    }

    // Create Account
    public void CreateAccount()
    {
        Console.Write("Enter Account Number: ");
        long.TryParse(Console.ReadLine(), out accountNumber);

        Console.Write("Enter Account Holder Name: ");
        accountHolderName = Console.ReadLine() ?? "";

        Console.Write("Enter Age: ");
        int.TryParse(Console.ReadLine(), out age);

        Console.Write("Enter Gender (M/F): ");
        string input = Console.ReadLine() ?? "M";
        gender = input.Length > 0 ? input[0] : 'M';

        Console.WriteLine("\nSelect Account Type");
        Console.WriteLine("1. Savings Account");
        Console.WriteLine("2. Current Account");
        Console.WriteLine("3. Salary Account");
        Console.Write("Enter Choice: ");

        int choice;
        int.TryParse(Console.ReadLine(), out choice);

        switch (choice)
        {
            case 1:
                accountType = "Savings";
                break;

            case 2:
                accountType = "Current";
                break;

            case 3:
                accountType = "Salary";
                break;

            default:
                accountType = "Other";
                Console.WriteLine("Invalid account type.");
                break;
        }

        Console.Write("Enter Initial Balance: ");
        decimal.TryParse(Console.ReadLine(), out balance);

        Console.Write("Set Account PIN: ");
        int.TryParse(Console.ReadLine(), out pin);

        isActive = true;

        Console.WriteLine("\nAccount Created Successfully!");
    }

    // Deposit Amount
    public void Deposit(decimal amount)
    {
        if (!isActive)
        {
            Console.WriteLine("Account is inactive.");
        }
        else if (amount > 0)
        {
            decimal previousBalance = balance;

            balance += amount;

            AddTransaction("Deposit", amount);

            Console.WriteLine("Previous Balance: Rs." + previousBalance);
            Console.WriteLine("Updated Balance: Rs." + balance);
            Console.WriteLine("Deposit Successful!");
        }
        else
        {
            Console.WriteLine("Invalid Deposit Amount.");
        }
    }

    // Withdraw Amount
    public void Withdraw(decimal amount)
    {
        if (!isActive)
        {
            Console.WriteLine("Account is inactive.");
            return;
        }

        if (amount <= 0)
        {
            Console.WriteLine("Amount must be greater than zero.");
        }
        else if (amount > MAXIMUM_WITHDRAWAL)
        {
            Console.WriteLine("Maximum withdrawal limit is Rs.25000.");
        }
        else if (balance - amount >= MINIMUM_BALANCE)
        {
            balance -= amount;

            AddTransaction("Withdrawal", amount);

            Console.WriteLine("Withdrawal Successful!");
            Console.WriteLine("Remaining Balance: Rs." + balance);
        }
        else
        {
            Console.WriteLine("Insufficient balance or minimum balance violation.");
        }
    }

    // Check Balance
    public decimal CheckBalance()
    {
        return balance;
    }

    // Display Account Details
    public void DisplayAccountDetails()
    {
        if (!isActive)
        {
            Console.WriteLine("Account is inactive.");
            return;
        }

        Console.WriteLine("\n========== BANK ACCOUNT DETAILS ==========");
        Console.WriteLine("Bank Name      : " + bankName);
        Console.WriteLine("Account Number : " + accountNumber);
        Console.WriteLine("Account Holder : " + accountHolderName);
        Console.WriteLine("Account Type   : " + accountType);
        Console.WriteLine("Age            : " + age);
        Console.WriteLine("Gender         : " + gender);
        Console.WriteLine("Balance        : Rs." + balance);
        Console.WriteLine("Account Status : Active");
        Console.WriteLine("Customer Type  : " + GetCustomerCategory());
        Console.WriteLine("Created Date   : " + accountCreatedDate);
    }

    // Customer Category
    public string GetCustomerCategory()
    {
        if (balance >= 100000)
            return "Platinum";
        else if (balance >= 50000)
            return "Gold";
        else if (balance >= 10000)
            return "Silver";
        else
            return "Regular";
    }

    // Add Transaction
    public void AddTransaction(string type, decimal amount)
    {
        transactions.Add(
            new Transaction(
                ++totalTransactions,
                type,
                amount,
                balance
            )
        );
    }

    // Display Transaction History
    public void DisplayTransactions()
    {
        Console.WriteLine("\n========== TRANSACTION HISTORY ==========");

        if (transactions.Count == 0)
        {
            Console.WriteLine("No transactions available.");
            return;
        }

        foreach (Transaction t in transactions)
        {
            Console.WriteLine("Transaction ID : " + t.TransactionId);
            Console.WriteLine("Type           : " + t.TransactionType);
            Console.WriteLine("Amount         : Rs." + t.Amount);
            Console.WriteLine("Date           : " + t.TransactionDate);
            Console.WriteLine("Balance        : Rs." + t.RemainingBalance);
            Console.WriteLine("--------------------------------");
        }
    }

    // Calculate Interest
    public decimal CalculateInterest()
    {
        decimal rate = accountType switch
        {
            "Savings" => 4m,
            "Current" => 0m,
            "Salary" => 3.5m,
            _ => 0m
        };

        decimal interest = Program.CalculateAnnualInterest(balance, rate);

        Console.WriteLine("Interest Rate: " + rate + "%");
        Console.WriteLine("Annual Interest: Rs." + interest);

        return interest;
    }

    // Transfer Amount
    public void TransferAmount(BankAccount receiver, decimal amount)
    {
        if (!isActive || !receiver.isActive)
        {
            Console.WriteLine("Both accounts must be active.");
            return;
        }

        if (amount <= 0)
        {
            Console.WriteLine("Invalid transfer amount.");
            return;
        }

        if (balance - amount < MINIMUM_BALANCE)
        {
            Console.WriteLine("Insufficient balance.");
            return;
        }

        balance -= amount;
        receiver.balance += amount;

        AddTransaction("Transfer Sent", amount);
        receiver.AddTransaction("Transfer Received", amount);

        Console.WriteLine("Transfer Successful!");
        Console.WriteLine("Sender Balance: Rs." + balance);
        Console.WriteLine("Receiver Balance: Rs." + receiver.balance);
    }
}

class Program
{
    static List<BankAccount> accounts = new List<BankAccount>();

    // Display Bank Name
    static void DisplayBankName()
    {
        Console.WriteLine("Welcome to " + BankAccount.bankName);
    }

    // Validate Account Number
    static bool ValidateAccountNumber(long number)
    {
        foreach (BankAccount account in accounts)
        {
            if (account.accountNumber == number)
                return false;
        }

        return number > 0;
    }

    // Display Bank Statistics
    static void DisplayBankStatistics()
    {
        Console.WriteLine("\n========== BANK STATISTICS ==========");
        Console.WriteLine("Bank Name: " + BankAccount.bankName);
        Console.WriteLine("Total Accounts: " + BankAccount.totalAccounts);
        Console.WriteLine("Total Transactions: " + BankAccount.totalTransactions);
    }

    // Display Menu
    static void DisplayMenu()
    {
        Console.WriteLine("\n====================================");
        Console.WriteLine("       BANKING MANAGEMENT SYSTEM");
        Console.WriteLine("====================================");
        Console.WriteLine("1. Create Bank Account");
        Console.WriteLine("2. Deposit Amount");
        Console.WriteLine("3. Withdraw Amount");
        Console.WriteLine("4. Check Balance");
        Console.WriteLine("5. Display Account Details");
        Console.WriteLine("6. Display Transaction History");
        Console.WriteLine("7. Calculate Interest");
        Console.WriteLine("8. Transfer Amount");
        Console.WriteLine("9. Display Bank Statistics");
        Console.WriteLine("10. Exit");
        Console.Write("Enter your choice: ");
    }

    // Get Account
    static BankAccount? GetAccount()
    {
        Console.Write("Enter Account Number: ");

        if (!long.TryParse(Console.ReadLine(), out long number))
        {
            Console.WriteLine("Invalid account number.");
            return null;
        }

        foreach (BankAccount account in accounts)
        {
            if (account.accountNumber == number)
                return account;
        }

        Console.WriteLine("Account not found.");
        return null;
    }

    // PIN Verification
    static bool VerifyPin(BankAccount account)
    {
        int attempts = 0;

        while (attempts < 3)
        {
            Console.Write("Enter Account PIN: ");

            if (int.TryParse(Console.ReadLine(), out int enteredPin)
                && enteredPin == account.pin)
            {
                Console.WriteLine("Login Successful!");
                break;
            }

            attempts++;

            Console.WriteLine("Incorrect PIN. Attempts left: " + (3 - attempts));
        }

        if (attempts == 3)
        {
            Console.WriteLine("Account Temporarily Locked.");
            return false;
        }

        return true;
    }

    // Pass by Value
    public static decimal CalculateAnnualInterest(decimal balance, decimal rate)
    {
        decimal interest = balance * rate / 100;
        return interest;
    }

    // ref Parameter
    public static void UpdateBalance(ref decimal balance, decimal amount)
    {
        balance += amount;
    }

    // out Parameter
    public static void CalculateLoanDetails(
        decimal principal,
        decimal rate,
        int years,
        out decimal interest,
        out decimal repayment,
        out decimal monthlyInstallment)
    {
        interest = (principal * rate * years) / 100;
        repayment = principal + interest;
        monthlyInstallment = repayment / (years * 12);
    }

    // Demonstrate Method Parameters
    static void DemonstrateParameters()
    {
        Console.WriteLine("\n========== METHOD PARAMETERS ==========");

        decimal balance = 5000;

        Console.WriteLine("Original Balance: Rs." + balance);

        decimal interest = CalculateAnnualInterest(balance, 4);

        Console.WriteLine("Interest: Rs." + interest);
        Console.WriteLine("Balance After Pass By Value: Rs." + balance);

        UpdateBalance(ref balance, 2000);

        Console.WriteLine("Updated Balance using ref: Rs." + balance);

        CalculateLoanDetails(
            100000,
            10,
            2,
            out decimal loanInterest,
            out decimal repayment,
            out decimal monthly
        );

        Console.WriteLine("Loan Interest: Rs." + loanInterest);
        Console.WriteLine("Total Repayment: Rs." + repayment);
        Console.WriteLine("Monthly Installment: Rs." + monthly);
    }

    // Main Method
    static void Main(string[] args)
    {
        Console.Clear();

        DisplayBankName();

        // Create First Account
        Console.WriteLine("\nCreate First Bank Account");

        BankAccount account1 = new BankAccount();
        account1.CreateAccount();

        if (!ValidateAccountNumber(account1.accountNumber))
        {
            Console.WriteLine("Invalid account number.");
            return;
        }

        accounts.Add(account1);

        // Create Second Account
        Console.WriteLine("\nCreate Second Bank Account");

        BankAccount account2 = new BankAccount();
        account2.CreateAccount();

        if (!ValidateAccountNumber(account2.accountNumber))
        {
            Console.WriteLine("Invalid account number.");
            return;
        }

        accounts.Add(account2);

        DemonstrateParameters();

        int choice;

        do
        {
            DisplayMenu();

            if (!int.TryParse(Console.ReadLine(), out choice))
            {
                Console.WriteLine("Invalid input.");
                continue;
            }

            switch (choice)
            {
                case 1:
                    BankAccount newAccount = new BankAccount();
                    newAccount.CreateAccount();

                    if (ValidateAccountNumber(newAccount.accountNumber))
                    {
                        accounts.Add(newAccount);
                        Console.WriteLine("Account Created Successfully!");
                    }
                    else
                    {
                        BankAccount.totalAccounts--;
                        Console.WriteLine("Invalid or duplicate account number.");
                    }
                    break;

                case 2:
                    BankAccount? depositAccount = GetAccount();

                    if (depositAccount != null && VerifyPin(depositAccount))
                    {
                        Console.Write("Enter Deposit Amount: ");

                        if (decimal.TryParse(Console.ReadLine(), out decimal amount))
                            depositAccount.Deposit(amount);
                        else
                            Console.WriteLine("Invalid amount.");
                    }
                    break;

                case 3:
                    BankAccount? withdrawAccount = GetAccount();

                    if (withdrawAccount != null && VerifyPin(withdrawAccount))
                    {
                        Console.Write("Enter Withdrawal Amount: ");

                        if (decimal.TryParse(Console.ReadLine(), out decimal amount))
                            withdrawAccount.Withdraw(amount);
                        else
                            Console.WriteLine("Invalid amount.");
                    }
                    break;

                case 4:
                    BankAccount? balanceAccount = GetAccount();

                    if (balanceAccount != null && VerifyPin(balanceAccount))
                        Console.WriteLine("Current Balance: Rs." + balanceAccount.CheckBalance());
                    break;

                case 5:
                    BankAccount? detailsAccount = GetAccount();

                    if (detailsAccount != null && VerifyPin(detailsAccount))
                        detailsAccount.DisplayAccountDetails();
                    break;

                case 6:
                    BankAccount? historyAccount = GetAccount();

                    if (historyAccount != null && VerifyPin(historyAccount))
                        historyAccount.DisplayTransactions();
                    break;

                case 7:
                    BankAccount? interestAccount = GetAccount();

                    if (interestAccount != null && VerifyPin(interestAccount))
                    {
                        interestAccount.CalculateInterest();

                        decimal projectedBalance = interestAccount.balance;

                        decimal rate = interestAccount.accountType switch
                        {
                            "Savings" => 4m,
                            "Current" => 0m,
                            "Salary" => 3.5m,
                            _ => 0m
                        };

                        for (int year = 1; year <= 5; year++)
                        {
                            projectedBalance += projectedBalance * rate / 100;

                            Console.WriteLine(
                                "Year " + year +
                                " Balance: Rs." + projectedBalance
                            );
                        }
                    }
                    break;

                case 8:
                    BankAccount? sender = GetAccount();

                    if (sender != null && VerifyPin(sender))
                    {
                        Console.Write("Enter Receiver Account Number: ");

                        if (long.TryParse(Console.ReadLine(), out long receiverNumber))
                        {
                            BankAccount? receiver = null;

                            foreach (BankAccount a in accounts)
                            {
                                if (a.accountNumber == receiverNumber)
                                {
                                    receiver = a;
                                    break;
                                }
                            }

                            if (receiver != null && receiver != sender)
                            {
                                Console.Write("Enter Transfer Amount: ");

                                if (decimal.TryParse(Console.ReadLine(), out decimal transferAmount))
                                    sender.TransferAmount(receiver, transferAmount);
                                else
                                    Console.WriteLine("Invalid amount.");
                            }
                            else
                            {
                                Console.WriteLine("Receiver account not found.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Invalid account number.");
                        }
                    }
                    break;

                case 9:
                    DisplayBankStatistics();
                    break;

                case 10:
                    Console.WriteLine("Thank you for using ABC Bank!");
                    break;

                default:
                    Console.WriteLine("Invalid menu option.");
                    break;
            }

            if (choice != 10)
            {
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
                Console.Clear();
            }

        } while (choice != 10);

        Console.WriteLine("Application Closed.");
    }
}

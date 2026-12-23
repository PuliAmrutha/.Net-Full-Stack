using System;
using System.Collections.Generic;

class BankAccount
{
    // Instance variables
    public long accountNumber;
    public string accountHolderName = "";
    public decimal balance;
    public string accountType = "";
    public int age;
    public char gender;
    public bool isActive;

    // Static variables
    public static string bankName = "ABC Bank";
    public static int totalAccounts = 0;
    public static int totalTransactions = 0;
    private static int nextTransactionId = 1;

    // Constants
    public const decimal MINIMUM_BALANCE = 500m;
    public const decimal MAXIMUM_WITHDRAWAL = 25000m;

    // Readonly
    public readonly DateTime accountCreatedDate = DateTime.Now;

    // Transaction list
    public List<Transaction> transactions = new List<Transaction>();

    // Create account
    public void CreateAccount()
    {
        if (isActive)
        {
            Console.WriteLine("Account already exists!");
            return;
        }

        Console.WriteLine("\n========== CREATE ACCOUNT ==========");

        Console.Write("Enter Account Number: ");

        while (!long.TryParse(Console.ReadLine(), out accountNumber) ||
               !ValidateAccountNumber(accountNumber))
        {
            Console.Write("Invalid account number. Enter again: ");
        }

        Console.Write("Enter Account Holder Name: ");
        accountHolderName = Console.ReadLine() ?? "";

        Console.Write("Enter Age: ");

        while (!int.TryParse(Console.ReadLine(), out age) || age <= 0)
        {
            Console.Write("Enter a valid age: ");
        }

        Console.Write("Enter Gender (M/F): ");

        while (true)
        {
            string input = Console.ReadLine() ?? "";

            if (input.Length == 1 &&
                (char.ToUpper(input[0]) == 'M' ||
                 char.ToUpper(input[0]) == 'F'))
            {
                gender = char.ToUpper(input[0]);
                break;
            }

            Console.Write("Enter M or F: ");
        }

        Console.WriteLine("\n1. Savings");
        Console.WriteLine("2. Current");
        Console.WriteLine("3. Salary");

        Console.Write("Enter Account Type: ");

        int choice;

        while (!int.TryParse(Console.ReadLine(), out choice) ||
               choice < 1 || choice > 3)
        {
            Console.Write("Enter 1, 2 or 3: ");
        }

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
        }

        Console.Write("Enter Initial Balance (minimum Rs.500): ");

        while (!decimal.TryParse(Console.ReadLine(), out balance) ||
               balance < MINIMUM_BALANCE)
        {
            Console.Write("Enter a valid balance: ");
        }

        isActive = true;
        totalAccounts++;

        Console.WriteLine("Account Created Successfully!");
    }

    // Static account number validation
    public static bool ValidateAccountNumber(long number)
    {
        return number > 0;
    }

    // Update balance using ref
    public static void UpdateBalance(ref decimal balance,
                                     decimal transactionAmount)
    {
        balance = balance + transactionAmount;
    }

    // Add successful transaction
    private void AddTransaction(string type, decimal amount)
    {
        Transaction transaction = new Transaction(
            nextTransactionId++,
            type,
            amount,
            balance
        );

        transactions.Add(transaction);
        totalTransactions++;
    }

    // Deposit
    public void Deposit(decimal amount)
    {
        if (!isActive)
        {
            Console.WriteLine("Account is inactive!");
            return;
        }

        if (amount > 0)
        {
            UpdateBalance(ref balance, amount);

            AddTransaction("Deposit", amount);

            Console.WriteLine("Deposit Successful!");
            Console.WriteLine("Updated Balance: Rs. " + balance);
        }
        else
        {
            Console.WriteLine("Deposit amount must be greater than zero!");
        }
    }

    // Withdraw
    public void Withdraw(decimal amount)
    {
        if (!isActive)
        {
            Console.WriteLine("Account is inactive!");
        }
        else if (amount <= 0)
        {
            Console.WriteLine("Amount must be greater than zero!");
        }
        else if (amount > MAXIMUM_WITHDRAWAL)
        {
            Console.WriteLine("Maximum withdrawal limit is Rs.25000!");
        }
        else if (amount > balance)
        {
            Console.WriteLine("Insufficient Balance!");
        }
        else if (balance - amount < MINIMUM_BALANCE)
        {
            Console.WriteLine("Minimum balance of Rs.500 must be maintained!");
        }
        else
        {
            UpdateBalance(ref balance, -amount);

            AddTransaction("Withdrawal", amount);

            Console.WriteLine("Withdrawal Successful!");
            Console.WriteLine("Remaining Balance: Rs. " + balance);
        }
    }

    // Check balance
    public decimal CheckBalance()
    {
        return balance;
    }

    // Customer category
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

    // Get interest rate using switch expression
    public decimal GetInterestRate()
    {
        return accountType switch
        {
            "Savings" => 4m,
            "Current" => 0m,
            "Salary" => 3.5m,
            _ => 0m
        };
    }

    // Calculate annual interest
    public decimal CalculateInterest()
    {
        decimal rate = GetInterestRate();

        return CalculateAnnualInterest(balance, rate);
    }

    // Pass-by-value method
    public decimal CalculateAnnualInterest(decimal balance, decimal rate)
    {
        decimal interest = (balance * rate) / 100;
        return interest;
    }

    // Projected balance for 5 years using for loop
    public void DisplayProjectedBalance()
    {
        decimal rate = GetInterestRate();
        decimal projectedBalance = balance;

        Console.WriteLine("\n========== PROJECTED BALANCE ==========");

        for (int year = 1; year <= 5; year++)
        {
            decimal interest = projectedBalance * rate / 100;
            projectedBalance += interest;

            Console.WriteLine(
                "Year " + year + ": Rs. " + projectedBalance
            );
        }
    }

    // Display account details
    public void DisplayAccountDetails()
    {
        if (!isActive)
        {
            Console.WriteLine("Account is inactive!");
            return;
        }

        Console.WriteLine("\n========== ACCOUNT DETAILS ==========");
        Console.WriteLine("Bank Name: " + bankName);
        Console.WriteLine("Account Number: " + accountNumber);
        Console.WriteLine("Account Holder: " + accountHolderName);
        Console.WriteLine("Age: " + age);
        Console.WriteLine("Gender: " + gender);
        Console.WriteLine("Account Type: " + accountType);
        Console.WriteLine("Balance: Rs. " + balance);
        Console.WriteLine("Account Status: Active");
        Console.WriteLine("Customer Category: " + GetCustomerCategory());
        Console.WriteLine("Created Date: " + accountCreatedDate);
    }

    // Display transaction history using foreach
    public void DisplayTransactions()
    {
        if (transactions.Count == 0)
        {
            Console.WriteLine("No transactions available.");
            return;
        }

        Console.WriteLine("\n========== TRANSACTION HISTORY ==========");

        foreach (Transaction transaction in transactions)
        {
            transaction.DisplayTransaction();
        }
    }

    // Transfer amount
    public void TransferAmount(BankAccount receiver, decimal amount)
    {
        if (!isActive || !receiver.isActive)
        {
            Console.WriteLine("Both accounts must be active!");
        }
        else if (receiver == this)
        {
            Console.WriteLine("Cannot transfer to the same account!");
        }
        else if (amount <= 0)
        {
            Console.WriteLine("Invalid transfer amount!");
        }
        else if (amount > balance)
        {
            Console.WriteLine("Insufficient balance!");
        }
        else if (balance - amount < MINIMUM_BALANCE)
        {
            Console.WriteLine("Minimum balance of Rs.500 must be maintained!");
        }
        else
        {
            UpdateBalance(ref balance, -amount);
            UpdateBalance(ref receiver.balance, amount);

            AddTransaction("Transfer Out", amount);
            receiver.AddTransaction("Transfer In", amount);

            Console.WriteLine("Transfer Successful!");
            Console.WriteLine("Sender Balance: Rs. " + balance);
            Console.WriteLine("Receiver Balance: Rs. " + receiver.balance);
        }
    }

    // Bank statistics
    public static void DisplayBankStatistics()
    {
        Console.WriteLine("\n========== BANK STATISTICS ==========");
        Console.WriteLine("Bank Name: " + bankName);
        Console.WriteLine("Total Accounts: " + totalAccounts);
        Console.WriteLine("Total Transactions: " + totalTransactions);
    }
}
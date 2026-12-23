using System;

class BankOperations
{
    // PIN verification using while loop
    public static bool VerifyPin()
    {
        int correctPin = 1234;
        int attempts = 0;

        while (attempts < 3)
        {
            Console.Write("Enter PIN: ");

            if (int.TryParse(Console.ReadLine(), out int enteredPin) &&
                enteredPin == correctPin)
            {
                Console.WriteLine("PIN Verified Successfully!");
                return true;
            }

            attempts++;

            Console.WriteLine("Incorrect PIN!");
            Console.WriteLine("Attempts remaining: " + (3 - attempts));
        }

        Console.WriteLine("Account temporarily locked!");
        return false;
    }

    // Multiple deposits using continue
    public static void ProcessMultipleDeposits(BankAccount account)
    {
        Console.Write("How many deposits do you want to make? ");

        if (!int.TryParse(Console.ReadLine(), out int count) || count <= 0)
        {
            Console.WriteLine("Invalid number!");
            return;
        }

        for (int i = 1; i <= count; i++)
        {
            Console.Write("Enter deposit amount " + i + ": ");

            if (!decimal.TryParse(Console.ReadLine(), out decimal amount) ||
                amount <= 0)
            {
                Console.WriteLine("Invalid deposit. Skipping...");
                continue;
            }

            account.Deposit(amount);
        }
    }

    // Menu display
    public static void DisplayMenu()
    {
        Console.WriteLine("\n==================================");
        Console.WriteLine("       BANKING MANAGEMENT SYSTEM");
        Console.WriteLine("==================================");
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
        Console.WriteLine("11. Create Receiver Account");
        Console.WriteLine("12. Multiple Deposits");
        Console.WriteLine("13. Projected Balance");
        Console.WriteLine("==================================");
    }
}
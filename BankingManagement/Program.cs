using System;

class Program
{
    static void Main(string[] args)
    {
        BankAccount account = new BankAccount();
        BankAccount receiver = new BankAccount();

        int choice;

        do
        {
            BankOperations.DisplayMenu();

            Console.Write("\nEnter your choice: ");

            if (!int.TryParse(Console.ReadLine(), out choice))
            {
                Console.WriteLine("Please enter a valid number!");
                continue;
            }

            switch (choice)
            {
                case 1:
                    account.CreateAccount();
                    break;

                case 2:
                    if (BankOperations.VerifyPin())
                    {
                        Console.Write("Enter Deposit Amount: ");

                        if (decimal.TryParse(Console.ReadLine(), out decimal depositAmount))
                        {
                            account.Deposit(depositAmount);
                        }
                        else
                        {
                            Console.WriteLine("Invalid amount!");
                        }
                    }
                    break;

                case 3:
                    if (BankOperations.VerifyPin())
                    {
                        Console.Write("Enter Withdrawal Amount: ");

                        if (decimal.TryParse(Console.ReadLine(), out decimal withdrawAmount))
                        {
                            account.Withdraw(withdrawAmount);
                        }
                        else
                        {
                            Console.WriteLine("Invalid amount!");
                        }
                    }
                    break;

                case 4:
                    Console.WriteLine(
                        "Current Balance: Rs. " + account.CheckBalance()
                    );
                    break;

                case 5:
                    account.DisplayAccountDetails();
                    break;

                case 6:
                    account.DisplayTransactions();
                    break;

                case 7:
                    if (account.isActive)
                    {
                        decimal interest = account.CalculateInterest();

                        Console.WriteLine("Account Type: " + account.accountType);
                        Console.WriteLine("Interest Rate: " + account.GetInterestRate() + "%");
                        Console.WriteLine("Annual Interest: Rs. " + interest);
                    }
                    else
                    {
                        Console.WriteLine("Create an account first!");
                    }
                    break;

                case 8:
                    if (BankOperations.VerifyPin())
                    {
                        if (!receiver.isActive)
                        {
                            Console.WriteLine("Create a receiver account first using option 11.");
                            break;
                        }

                        Console.Write("Enter Transfer Amount: ");

                        if (decimal.TryParse(Console.ReadLine(), out decimal transferAmount))
                        {
                            account.TransferAmount(receiver, transferAmount);
                        }
                        else
                        {
                            Console.WriteLine("Invalid amount!");
                        }
                    }
                    break;

                case 9:
                    BankAccount.DisplayBankStatistics();
                    break;

                case 10:
                    Console.WriteLine("Thank you for using Andhra Bank!");
                    break;

                case 11:
                    receiver.CreateAccount();
                    break;

                case 12:
                    if (BankOperations.VerifyPin())
                    {
                        BankOperations.ProcessMultipleDeposits(account);
                    }
                    break;

                case 13:
                    if (account.isActive)
                    {
                        account.DisplayProjectedBalance();
                    }
                    else
                    {
                        Console.WriteLine("Create an account first!");
                    }
                    break;

                case 14:
                    Console.Write("Enter Loan Amount: ");
                    decimal loanAmount;

                    if (!decimal.TryParse(Console.ReadLine(), out loanAmount) ||
                        loanAmount <= 0)
                    {
                        Console.WriteLine("Invalid loan amount!");
                        break;
                    }

                    Console.Write("Enter Interest Rate: ");
                    decimal rate;

                    if (!decimal.TryParse(Console.ReadLine(), out rate) || rate < 0)
                    {
                        Console.WriteLine("Invalid interest rate!");
                        break;
                    }

                    Console.Write("Enter Loan Period in Years: ");
                    int years;

                    if (!int.TryParse(Console.ReadLine(), out years) || years <= 0)
                    {
                        Console.WriteLine("Invalid loan period!");
                        break;
                    }

                    LoanCalculator.CalculateLoanDetails(
                        loanAmount,
                        rate,
                        years,
                        out decimal totalInterest,
                        out decimal totalRepayment,
                        out decimal monthlyInstallment
                    );

                    Console.WriteLine("\n========== LOAN DETAILS ==========");
                    Console.WriteLine("Loan Amount: Rs. " + loanAmount);
                    Console.WriteLine("Total Interest: Rs. " + totalInterest);
                    Console.WriteLine("Total Repayment: Rs. " + totalRepayment);
                    Console.WriteLine("Monthly Installment: Rs. " + monthlyInstallment);
                    break;

                default:
                    Console.WriteLine("Invalid Menu Option!");
                    break;
            }

        } while (choice != 10);
    }
}
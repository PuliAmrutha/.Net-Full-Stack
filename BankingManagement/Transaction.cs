using System;

class Transaction
{
    public int transactionId;
    public string transactionType;
    public decimal transactionAmount;
    public DateTime transactionDate;
    public decimal remainingBalance;

    public Transaction(int id, string type, decimal amount, decimal balance)
    {
        transactionId = id;
        transactionType = type;
        transactionAmount = amount;
        transactionDate = DateTime.Now;
        remainingBalance = balance;
    }

    public void DisplayTransaction()
    {
        Console.WriteLine("--------------------------------");
        Console.WriteLine("Transaction ID: " + transactionId);
        Console.WriteLine("Type: " + transactionType);
        Console.WriteLine("Amount: Rs. " + transactionAmount);
        Console.WriteLine("Date: " + transactionDate);
        Console.WriteLine("Remaining Balance: Rs. " + remainingBalance);
    }
}
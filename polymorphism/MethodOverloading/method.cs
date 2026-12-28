using System;

class Bank
{
    // Deposit using Cash
    public void Deposit(double amount)
    {
        Console.WriteLine("Cash Deposit");
        Console.WriteLine("Amount: " + amount);
    }

    // Deposit using Cheque
    public void Deposit(double amount, string chequeNumber)
    {
        Console.WriteLine("Cheque Deposit");
        Console.WriteLine("Amount: " + amount);
        Console.WriteLine("Cheque Number: " + chequeNumber);
    }

    // Deposit using Online Banking
    public void Deposit(double amount, string transactionId, string mode)
    {
        Console.WriteLine("Online Deposit");
        Console.WriteLine("Amount: " + amount);
        Console.WriteLine("Transaction ID: " + transactionId);
        Console.WriteLine("Mode: " + mode);
    }
}


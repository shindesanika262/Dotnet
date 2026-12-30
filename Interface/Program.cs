
using System;
using BankingApp;

class Program
{
    static void Main(string[] args)
    {
        // Interface reference
        IBank bank = new SBI();

        bank.CheckBalance();

        bank.Deposit(2000);

        bank.Withdraw(1000);

        bank.CheckBalance();
    }
}

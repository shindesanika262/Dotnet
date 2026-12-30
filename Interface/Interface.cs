
using System;

namespace BankingApp
{
    // Interface
    public interface IBank
    {
        void Deposit(double amount);
        void Withdraw(double amount);
        void CheckBalance();
    }

    // Implementing Interface
    public class SBI : IBank
    {
        private double balance = 5000;

        public void Deposit(double amount)
        {
            balance = balance + amount;
            Console.WriteLine("Deposited: " + amount);
        }

        public void Withdraw(double amount)
        {
            if (amount <= balance)
            {
                balance = balance - amount;
                Console.WriteLine("Withdrawn: " + amount);
            }
            else
            {
                Console.WriteLine("Insufficient Balance");
            }
        }

        public void CheckBalance()
        {
            Console.WriteLine("Current Balance: " + balance);
        }
    }
}

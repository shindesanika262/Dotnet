using System;

namespace encapsulation;

class Program
{
    static void Main(string[] args)
    {
        Bank b = new Bank();

        // Set Values
        b.AccountHolder = "Sanika";
        b.Balance = 5000;

        // Get Values
        b.Display();
    }
}
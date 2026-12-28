using System;
class Program
{
    static void Main()
    {
        Bank b = new Bank();

        b.Deposit(5000);

        Console.WriteLine("----------------");

        b.Deposit(10000, "CHQ101");

        Console.WriteLine("----------------");

        b.Deposit(15000, "TXN123", "UPI");
    }
}
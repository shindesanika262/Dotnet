
using System;

namespace abstraction;

class Program
{
    static void Main(string[] args)
    {
        Bank b;

        b = new SBI();
        b.Display();
        b.Withdraw();

        Console.WriteLine("----------------");

        b = new HDFC();
        b.Display();
        b.Withdraw();
    }
}
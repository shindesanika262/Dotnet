namespace abstraction;

// Abstract Parent Class
abstract class Bank
{
    // Abstract Method
    public abstract void Withdraw();

    // Normal Method
    public void Display()
    {
        Console.WriteLine("Welcome to Bank");
    }
}

// Child Class
class SBI : Bank
{
    public override void Withdraw()
    {
        Console.WriteLine("SBI: Withdraw Money");
    }
}

// Child Class
class HDFC : Bank
{
    public override void Withdraw()
    {
        Console.WriteLine("HDFC: Withdraw Money");
    }
}
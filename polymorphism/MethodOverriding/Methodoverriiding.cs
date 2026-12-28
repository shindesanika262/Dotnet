namespace overriding;

//parent class

class BankAccount{
    public virtual void Withdraw(double amount){
    Console.WriteLine("Bank Account Withdrawl");
    Console.WriteLine("Withdraw Amount:" +amount);
    }
}

//child class1

class SavingAccount: BankAccount{
    public override void Withdraw(double amount){
        Console.WriteLine("Saving Account");
        Console.WriteLine("Withdraw Amount: " + amount);
        Console.WriteLine("Minimum Balance should be maintained.");
    }
}

// Child Class 2
class CurrentAccount : BankAccount
{
    public override void Withdraw(double amount)
    {
        Console.WriteLine("Current Account");
        Console.WriteLine("Withdraw Amount: " + amount);
        Console.WriteLine("Overdraft facility available.");
    }
}

// Child Class 3
class SalaryAccount : BankAccount
{
    public override void Withdraw(double amount)
    {
        Console.WriteLine("Salary Account");
        Console.WriteLine("Withdraw Amount: " + amount);
        Console.WriteLine("Zero balance facility available.");
    }
}
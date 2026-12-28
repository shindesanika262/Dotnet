using overriding;

class Program
{
    static void Main()
    {
        BankAccount account;

        account = new SavingAccount();
        account.Withdraw(5000);

        Console.WriteLine("------------------");

        account = new CurrentAccount();
        account.Withdraw(10000);

        Console.WriteLine("------------------");

        account = new SalaryAccount();
        account.Withdraw(3000);
    }
}
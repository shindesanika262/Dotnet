namespace encapsulation;

class Bank
{
    // Private Variables
    private string accountHolder;
    private double balance;

    // Get and Set
    public string AccountHolder
    {
        get { return accountHolder; }
        set { accountHolder = value; }
    }

    public double Balance
    {
        get { return balance; }
        set
        {
            if (value >= 0)
            {
                balance = value;
            }
        }
    }

    // Display Method
    public void Display()
    {
        Console.WriteLine("Account Holder: " + AccountHolder);
        Console.WriteLine("Balance: " + Balance);
    }
}
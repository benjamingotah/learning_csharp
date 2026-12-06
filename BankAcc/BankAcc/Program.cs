
BankAccount account = new("Benjamin", -500m);

account.Deposit(500m);
account.Withdraw(3000m);

Console.WriteLine("Account Balance:"+ account.Balance);




public class BankAccount
{
    public string HolderName { get; }
    public decimal Balance { get; private set; } 

    // Write your constructor here.
    public BankAccount(string HolderName, decimal Balance)
    {
        if (Balance < 0)
        {
            throw new ArgumentException("The Balance can't be negative");        }
        this.HolderName = HolderName;
        this.Balance = Balance;

    }

    // Write your Deposit method here.
    public void Deposit(decimal amount)
    {
        if (amount <= 0) {
            Console.WriteLine("Cannot deposit an amount not less than 0!");
            return;
        } 

        this.Balance += amount;
    }
    // Write your Withdraw method here.

    public void Withdraw(decimal amount)
    {
        if (amount <= 0 || amount > this.Balance) {
            Console.WriteLine($"You cannot withdraw {amount}");
            return;
        }

        this.Balance -= amount;
    }
}
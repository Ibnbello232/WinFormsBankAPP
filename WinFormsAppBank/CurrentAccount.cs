// Derived class for Current Account
using BankingApp;

public class CurrentAccount : Account
{
    private const decimal OverdraftLimit = 1000.0m; // Example overdraft limit

    public CurrentAccount(long accountNumber, string accountName, string userName, decimal balance, int pin )
        : base(accountNumber, accountName, userName, balance, pin, "Current")
    {
    }

    public override bool Withdraw(decimal amount, int pin)
    {
        if (Pin == pin && amount > 0 && Balance + OverdraftLimit >= amount)
        {
            Balance -= amount;
            return true;
        }
        return false;
    }
}

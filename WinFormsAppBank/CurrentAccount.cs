

public class CurrentAccount : Account
{
    public override string AccountType => "Current";
    public decimal OverdraftLimit { get; set; } = 1000;

    public CurrentAccount(string accountNumber, string accountHolderName, decimal initialBalance = 0)
        : base(accountNumber, accountHolderName, initialBalance)
    {
    }

    public override bool Withdraw(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Withdrawal amount must be positive");

        if (amount > Balance + OverdraftLimit)
            return false;

        Balance -= amount;
        return true;
    }
}
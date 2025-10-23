public class SavingsAccount : Account
{
    public override string AccountType => "Savings";
    private const decimal MinimumBalance = 100;

    public SavingsAccount(string accountNumber, string accountHolderName, decimal initialBalance = 0)
        : base(accountNumber, accountHolderName, initialBalance)
    {
        if (initialBalance < MinimumBalance)
            throw new ArgumentException($"Savings account requires minimum balance of {MinimumBalance}");
    }

    public override bool Withdraw(decimal amount)
    {
        if (Balance - amount < MinimumBalance)
            return false;

        return base.Withdraw(amount);
    }
}
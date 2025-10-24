// Derived class for Saving Account
using BankingApp;

public class SavingAccount : Account
{
    public SavingAccount(long accountNumber, string accountName, string userName, decimal balance, int pin)
        : base(accountNumber, accountName, userName, balance, pin, "Saving")
    {
    }

    // Can add specific logic for saving accounts, e.g., interest calculation
}

using BankingApp;

public class Bank
{
    private List<Account> accounts = new List<Account>();
    private Random random = new Random();

    public Account CreateAccount(string accountName, string userName, int pin, string accountType)
    {
        long accountNumber;
        do
        {
            accountNumber = random.NextInt64(0000000000L, 9999999999L);
        } while (accounts.Any(a => a.AccountNumber == accountNumber));

        Account newAccount = accountType == "Saving" ?
            new SavingAccount(accountNumber, accountName, userName, 0.0m, pin) :
            new CurrentAccount(accountNumber, accountName, userName, 0.0m, pin);
        accounts.Add(newAccount);
        return newAccount;
    }

    public Account Login(string userName, int pin)
    {
        var account = accounts.FirstOrDefault(a => a.UserName == userName);
        if (account != null && account.Pin == pin)
        {
            return account;
        }
        return null;
    }

    public Account FindAccount(string userName)
    {
        return accounts.FirstOrDefault(a => a.UserName == userName);
    }

    internal Account Login(string userName)
    {
        throw new NotImplementedException();
    }
}
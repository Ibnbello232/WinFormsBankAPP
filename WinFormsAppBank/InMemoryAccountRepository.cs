public class InMemoryAccountRepository : IAccountRepository
{
    private readonly Dictionary<string, Account> _accounts = new Dictionary<string, Account>();
    private int _accountCounter = 1001;

    public void AddAccount(Account account)
    {
        if (_accounts.ContainsKey(account.AccountNumber))
            throw new ArgumentException("Account number already exists");

        _accounts[account.AccountNumber] = account;
    }

    public Account GetAccount(string accountNumber)
    {
        _accounts.TryGetValue(accountNumber, out var account);
        return account;
    }

    public IEnumerable<Account> GetAllAccounts()
    {
        return _accounts.Values.OrderBy(a => a.AccountNumber);
    }

    public bool RemoveAccount(string accountNumber)
    {
        return _accounts.Remove(accountNumber);
    }

    public string GenerateAccountNumber()
    {
        return $"ACC{_accountCounter++:D8}";
    }
}
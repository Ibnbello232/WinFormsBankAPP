class BankingService : IBankingService
{
    private readonly IAccountRepository _accountRepository;

    public BankingService(IAccountRepository accountRepository)
    {
        _accountRepository = accountRepository ?? throw new ArgumentNullException(nameof(accountRepository));
    }

    public Account CreateAccount(string accountHolderName, string accountType, decimal initialBalance)
    {
        if (string.IsNullOrWhiteSpace(accountHolderName))
            throw new ArgumentException("Account holder name is required");

        if (initialBalance < 0)
            throw new ArgumentException("Initial balance cannot be negative");

        var accountNumber = _accountRepository.GenerateAccountNumber();
        Account account = accountType.ToLower() switch
        {
            "savings" => new SavingsAccount(accountNumber, accountHolderName, initialBalance),
            "current" => new CurrentAccount(accountNumber, accountHolderName, initialBalance),
            _ => throw new ArgumentException("Invalid account type. Must be 'Savings' or 'Current'")
        };

        _accountRepository.AddAccount(account);
        return account;
    }

    public IEnumerable<Account> GetAllAccounts()
    {
        return _accountRepository.GetAllAccounts();
    }

    public Account GetAccount(string accountNumber)
    {
        var account = _accountRepository.GetAccount(accountNumber);
        if (account == null)
            throw new ArgumentException("Account not found");
        return account;
    }

    public bool Deposit(string accountNumber, decimal amount)
    {
        var account = GetAccount(accountNumber);

        try
        {
            account.Deposit(amount);
            return true;
        }
        catch
        {
            return false;
        }
    }

    public bool Withdraw(string accountNumber, decimal amount)
    {
        var account = GetAccount(accountNumber);
        return account.Withdraw(amount);
    }

    public bool Transfer(string fromAccountNumber, string toAccountNumber, decimal amount)
    {
        var fromAccount = GetAccount(fromAccountNumber);
        var toAccount = GetAccount(toAccountNumber);

        return fromAccount.Transfer(toAccount, amount);
    }
}

class BankingService : IBankingService
{
    private readonly IAccountRepository _accountRepository;

    public BankingService(IAccountRepository accountRepository)
    {
        _accountRepository = accountRepository ?? throw new ArgumentNullException(nameof(accountRepository));
    }

    public Account CreateAccount(string accountHolderName, string accountType, decimal initialBalance)
    {
        if (string.IsNullOrWhiteSpace(accountHolderName))
            throw new ArgumentException("Account holder name is required");

        if (initialBalance < 0)
            throw new ArgumentException("Initial balance cannot be negative");

        var accountNumber = _accountRepository.GenerateAccountNumber();
        Account account = accountType.ToLower() switch
        {
            "savings" => new SavingsAccount(accountNumber, accountHolderName, initialBalance),
            "current" => new CurrentAccount(accountNumber, accountHolderName, initialBalance),
            _ => throw new ArgumentException("Invalid account type. Must be 'Savings' or 'Current'")
        };

        _accountRepository.AddAccount(account);
        return account;
    }

    public IEnumerable<Account> GetAllAccounts()
    {
        return _accountRepository.GetAllAccounts();
    }

    public Account GetAccount(string accountNumber)
    {
        var account = _accountRepository.GetAccount(accountNumber);
        if (account == null)
            throw new ArgumentException("Account not found");
        return account;
    }

    public bool Deposit(string accountNumber, decimal amount)
    {
        var account = GetAccount(accountNumber); 

        try
        {
            account.Deposit(amount);
            return true;
        }
        catch
        {
            return false;
        }
    }

    public bool Withdraw(string accountNumber, decimal amount) 
    {
        var account = GetAccount(accountNumber);
        return account.Withdraw(amount);
    }

    public bool Transfer(string fromAccountNumber, string toAccountNumber, decimal amount)
    {
        var fromAccount = GetAccount(fromAccountNumber);
        var toAccount = GetAccount(toAccountNumber);

        return fromAccount.Transfer(toAccount, amount);
    }
}
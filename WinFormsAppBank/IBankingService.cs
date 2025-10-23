// Service Layer
public interface IBankingService
{
    Account CreateAccount(string accountHolderName, string accountType, decimal initialBalance);
    IEnumerable<Account> GetAllAccounts();
    Account GetAccount(string accountNumber);
    bool Deposit(string accountNumber, decimal amount);
    bool Withdraw(string accountNumber, decimal amount);
    bool Transfer(string fromAccountNumber, string toAccountNumber, decimal amount);
}
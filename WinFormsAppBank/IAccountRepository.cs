Repository Interface and Implementation
    public interface IAccountRepository
{
    void AddAccount(Account account);
    Account GetAccount(string accountNumber);
    IEnumerable<Account> GetAllAccounts();
    bool RemoveAccount(string accountNumber);
    string GenerateAccountNumber();
}
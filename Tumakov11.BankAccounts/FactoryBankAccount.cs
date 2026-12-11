using System.Collections;

namespace Tumakov11.BankAccounts;

public class FactoryBankAccount
{
    private readonly Hashtable _accounts = new();

    public string CreateAccount(string ownerName)
    {
        var account = new BankAccount(ownerName);
        _accounts.Add(account.AccountNumber, account);
        return account.AccountNumber;
    }

    public string CreateAccount(string ownerName, decimal initialBalance)
    {
        var account = new BankAccount(ownerName, initialBalance);
        _accounts.Add(account.AccountNumber, account);
        return account.AccountNumber;
    }

    public string CreateAccount(string ownerName, decimal initialBalance, BankAccountType accountType)
    {
        var account = new BankAccount(ownerName, initialBalance, accountType);
        _accounts.Add(account.AccountNumber, account);
        return account.AccountNumber;
    }

    public BankAccount? GetAccount(string accountNumber)
    {
        return _accounts[accountNumber] as BankAccount;
    }

    public bool CloseAccount(string accountNumber)
    {
        if (!_accounts.ContainsKey(accountNumber))
        {
            return false;
        }

        _accounts.Remove(accountNumber);
        return true;
    }

    public bool ContainsAccount(string accountNumber)
    {
        return _accounts.ContainsKey(accountNumber);
    }

    public int Count => _accounts.Count;
}

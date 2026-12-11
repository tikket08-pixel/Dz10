using System.Collections;

namespace Tumakov11.BankAccounts;

/// <summary>
/// Фабрика банковских счетов (упражнение 11.1).
/// Хранит все созданные счета в хеш-таблице по номеру счёта.
/// </summary>
public class FactoryBankAccount
{
    private readonly Hashtable _accounts = new();

    /// <summary>Создаёт счёт с нулевым балансом и возвращает его номер.</summary>
    public string CreateAccount(string ownerName)
    {
        var account = new BankAccount(ownerName);
        _accounts.Add(account.AccountNumber, account);
        return account.AccountNumber;
    }

    /// <summary>Создаёт счёт с заданным балансом и возвращает его номер.</summary>
    public string CreateAccount(string ownerName, decimal initialBalance)
    {
        var account = new BankAccount(ownerName, initialBalance);
        _accounts.Add(account.AccountNumber, account);
        return account.AccountNumber;
    }

    /// <summary>Создаёт счёт с заданным балансом и типом и возвращает его номер.</summary>
    public string CreateAccount(string ownerName, decimal initialBalance, BankAccountType accountType)
    {
        var account = new BankAccount(ownerName, initialBalance, accountType);
        _accounts.Add(account.AccountNumber, account);
        return account.AccountNumber;
    }

    /// <summary>Возвращает счёт по номеру или null, если счёт не найден.</summary>
    public BankAccount? GetAccount(string accountNumber)
    {
        return _accounts[accountNumber] as BankAccount;
    }

    /// <summary>Закрывает счёт: удаляет его из хеш-таблицы.</summary>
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

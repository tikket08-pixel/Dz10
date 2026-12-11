namespace Tumakov11.BankAccounts;

/// <summary>
/// Банковский счёт. Конструкторы имеют модификатор internal, поэтому создавать
/// счета можно только изнутри сборки — через фабрику <see cref="FactoryBankAccount"/>.
/// </summary>
public class BankAccount
{
    private static long _nextAccountNumber = 1;

    private readonly string _accountNumber;
    private decimal _balance;
    private readonly string _ownerName;
    private readonly BankAccountType _accountType;

    public string AccountNumber => _accountNumber;
    public decimal Balance => _balance;
    public string OwnerName => _ownerName;
    public BankAccountType AccountType => _accountType;

    internal BankAccount(string ownerName)
        : this(ownerName, 0m, BankAccountType.Debit)
    {
    }

    internal BankAccount(string ownerName, decimal initialBalance)
        : this(ownerName, initialBalance, BankAccountType.Debit)
    {
    }

    internal BankAccount(string ownerName, decimal initialBalance, BankAccountType accountType)
    {
        if (string.IsNullOrWhiteSpace(ownerName))
        {
            throw new ArgumentException("Имя владельца не может быть пустым.", nameof(ownerName));
        }

        if (initialBalance < 0m)
        {
            throw new ArgumentOutOfRangeException(nameof(initialBalance), "Начальный баланс не может быть отрицательным.");
        }

        _accountNumber = (_nextAccountNumber++).ToString();
        _ownerName = ownerName.Trim();
        _balance = initialBalance;
        _accountType = accountType;
    }

    public void Deposit(decimal amount)
    {
        if (amount <= 0m)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Сумма пополнения должна быть положительной.");
        }

        _balance += amount;
    }

    public bool Withdraw(decimal amount)
    {
        if (amount <= 0m)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Сумма снятия должна быть положительной.");
        }

        if (_balance < amount)
        {
            return false;
        }

        _balance -= amount;
        return true;
    }

    public override string ToString()
    {
        return $"Счёт №{_accountNumber} | Владелец: {_ownerName} | Тип: {_accountType} | Баланс: {_balance:N2}";
    }
}

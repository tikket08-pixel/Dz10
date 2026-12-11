namespace Tumakov12.BankAccounts;

/// <summary>
/// Банковский счёт для упражнения 12.1: переопределены ToString, Equals,
/// GetHashCode и операторы == / !=.
/// </summary>
public class BankAccount
{
    public string AccountNumber { get; }
    public string OwnerName { get; }
    public decimal Balance { get; set; }

    public BankAccount(string accountNumber, string ownerName, decimal balance)
    {
        if (string.IsNullOrWhiteSpace(accountNumber))
        {
            throw new ArgumentException("Номер счёта не может быть пустым.", nameof(accountNumber));
        }

        if (string.IsNullOrWhiteSpace(ownerName))
        {
            throw new ArgumentException("Имя владельца не может быть пустым.", nameof(ownerName));
        }

        AccountNumber = accountNumber.Trim();
        OwnerName = ownerName.Trim();
        Balance = balance;
    }

    public override string ToString()
    {
        return $"Счёт №{AccountNumber} | Владелец: {OwnerName} | Баланс: {Balance:N2}";
    }

    public override bool Equals(object? obj)
    {
        if (obj is not BankAccount other)
        {
            return false;
        }

        return AccountNumber == other.AccountNumber
               && OwnerName == other.OwnerName
               && Balance == other.Balance;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(AccountNumber, OwnerName, Balance);
    }

    public static bool operator ==(BankAccount? left, BankAccount? right)
    {
        return object.Equals(left, right);
    }

    public static bool operator !=(BankAccount? left, BankAccount? right)
    {
        return !object.Equals(left, right);
    }
}

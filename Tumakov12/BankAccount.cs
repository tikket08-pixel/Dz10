using System;

namespace Tumakov12.BankAccounts
{
    public class BankAccount
    {
        public string AccountNumber;
        public string OwnerName;
        public decimal Balance;

        public BankAccount(string accountNumber, string ownerName, decimal balance)
        {
            if (accountNumber == null || accountNumber.Trim().Length == 0)
            {
                throw new ArgumentException("Номер счёта не может быть пустым.", "accountNumber");
            }

            if (ownerName == null || ownerName.Trim().Length == 0)
            {
                throw new ArgumentException("Имя владельца не может быть пустым.", "ownerName");
            }

            AccountNumber = accountNumber.Trim();
            OwnerName = ownerName.Trim();
            Balance = balance;
        }

        public override string ToString()
        {
            return "Счёт №" + AccountNumber + " | Владелец: " + OwnerName + " | Баланс: " + Balance.ToString("N2");
        }

        public override bool Equals(object obj)
        {
            BankAccount other = obj as BankAccount;
            if (other == null)
            {
                return false;
            }

            return AccountNumber == other.AccountNumber &&
                   OwnerName == other.OwnerName &&
                   Balance == other.Balance;
        }

        public override int GetHashCode()
        {
            int hash = 17;
            hash = hash * 31 + AccountNumber.GetHashCode();
            hash = hash * 31 + OwnerName.GetHashCode();
            hash = hash * 31 + Balance.GetHashCode();
            return hash;
        }

        public static bool operator ==(BankAccount left, BankAccount right)
        {
            if ((object)left == null && (object)right == null)
            {
                return true;
            }

            if ((object)left == null || (object)right == null)
            {
                return false;
            }

            return left.Equals(right);
        }

        public static bool operator !=(BankAccount left, BankAccount right)
        {
            return !(left == right);
        }
    }
}

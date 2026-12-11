using System;

namespace Tumakov11.BankAccounts
{
    public class BankAccount
    {
        private static long _nextAccountNumber = 1;

        private string _accountNumber;
        private decimal _balance;
        private string _ownerName;
        private BankAccountType _accountType;

        public string AccountNumber
        {
            get { return _accountNumber; }
        }

        public decimal Balance
        {
            get { return _balance; }
        }

        public string OwnerName
        {
            get { return _ownerName; }
        }

        public BankAccountType AccountType
        {
            get { return _accountType; }
        }

        internal BankAccount(string ownerName) : this(ownerName, 0m, BankAccountType.Debit)
        {
        }

        internal BankAccount(string ownerName, decimal initialBalance) : this(ownerName, initialBalance, BankAccountType.Debit)
        {
        }

        internal BankAccount(string ownerName, decimal initialBalance, BankAccountType accountType)
        {
            if (ownerName == null || ownerName.Trim().Length == 0)
            {
                throw new ArgumentException("Имя владельца не может быть пустым.", "ownerName");
            }

            if (initialBalance < 0m)
            {
                throw new ArgumentOutOfRangeException("initialBalance", "Начальный баланс не может быть отрицательным.");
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
                throw new ArgumentOutOfRangeException("amount", "Сумма пополнения должна быть положительной.");
            }

            _balance += amount;
        }

        public bool Withdraw(decimal amount)
        {
            if (amount <= 0m)
            {
                throw new ArgumentOutOfRangeException("amount", "Сумма снятия должна быть положительной.");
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
            return "Счёт №" + _accountNumber + " | Владелец: " + _ownerName + " | Тип: " + _accountType + " | Баланс: " + _balance.ToString("N2");
        }
    }
}

namespace tumakov10
{
    public class BankAccount_dz12
    {
        internal class MyBankAccount
        {
            private static long nextAccountNumber = 0;
            private string accountNumber;
            private decimal balance;
            private string ownerName;

            public string AccountNumber => accountNumber;
            public decimal Balance
            {
                get { return balance; }
                set { balance = value; }
            }
            public string OwnerName
            {
                get { return ownerName; }
                set { ownerName = value; }
            }

            internal MyBankAccount(decimal initialBalance, string ownerName)
            {
                accountNumber = GenerateAccountNumber();
                Balance = initialBalance;
                OwnerName = ownerName;
            }

            private string GenerateAccountNumber()
            {
                return nextAccountNumber++.ToString();
            }

            //Реализуем метод ToString(), выводящий полную информацию о счёте
            public override string ToString()
            {
                return $"Номер счёта: {accountNumber}, Имя владельца: {ownerName}, Текущий баланс: {balance}";
            }

            //Переопределим метод Equals()
            public override bool Equals(object obj)
            {
                if (obj is MyBankAccount other)
                {
                    return accountNumber.Equals(other.accountNumber) &&
                           balance == other.balance &&
                           ownerName.Equals(other.ownerName);
                }
                return false;
            }

            //Переопределим метод GetHashCode()
            public override int GetHashCode()
            {
                unchecked
                {
                    int hash = 17;
                    hash = hash * 23 + accountNumber.GetHashCode();
                    hash = hash * 23 + balance.GetHashCode();
                    hash = hash * 23 + ownerName.GetHashCode();
                    return hash;
                }
            }

            //Перегрузка оператора ==
            public static bool operator ==(MyBankAccount a, MyBankAccount b)
            {
                if ((object)a == null || (object)b == null)
                    return object.ReferenceEquals(a, b);
                return a.Equals(b);
            }

            //Перегрузка оператора !=
            public static bool operator !=(MyBankAccount a, MyBankAccount b)
            {
                return !(a == b);
            }


        }
    }
}


using tumakov10.BankAccounts;

namespace tumakov10.BankAccount7._1
{
    public class MyBankAccount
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

        public void ShowAccountDetails()
        {
            Console.WriteLine($"Номер счёта: {accountNumber}");
            Console.WriteLine($"Имя владельца: {ownerName}");
            Console.WriteLine($"Текущий баланс: {balance}");
        }

        public void Deposit(decimal amount)
        {
            balance += amount;
            Console.WriteLine($"{amount} зачислено на счёт");
        }

        public bool Withdraw(decimal amount)
        {
            if (balance >= amount)
            {
                balance -= amount;
                Console.WriteLine($"{amount} снято со счёта");
                return true;
            }
            else
            {
                Console.WriteLine("Недостаточно средств на счёте");
                return false;
            }
        }

        public bool Transfer(MyBankAccount recipient, decimal sum)
        {
            if (balance >= sum && sum > 0)
            {
                balance -= sum;
                recipient.Balance += sum;
                Console.WriteLine($"Переведено {sum} руб на другой счёт");
                return true;
            }
            else
            {
                Console.WriteLine("Недостаточно средств для перевода или сумма равна нулю");
                return false;
            }
        }
    }
}


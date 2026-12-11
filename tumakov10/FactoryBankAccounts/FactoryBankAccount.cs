using tumakov10.BankAccounts;

namespace tumakov10.FactoryBankAccounts
{
    public class FactoryBankAccount
    {
        private Dictionary<string, BankAccount> accounts = new Dictionary<string, BankAccount>();

        //Метод для создания нового счёта без начальной суммы
        public void CreateAccount(string accountNumber, string ownerName)
        {

            var account = new BankAccount(accountNumber, ownerName);
            if (!accounts.ContainsKey(accountNumber))
            { // проверяем, существует ли уже счёт с таким же номером
                accounts.Add(accountNumber, account);
            }
        }

        //Метод для создания нового счёта с начальной суммой
        public void CreateAccount(string accountNumber, string ownerName, decimal myBalance)
        {
            var account = new BankAccount(accountNumber, ownerName, myBalance);
            if (!accounts.ContainsKey(accountNumber))
            {
                accounts.Add(accountNumber, account);
            }
        }
        //Метод закрытия счёта
        public bool CloseAccount(string accountNumber)
        {
            return accounts.Remove(accountNumber);
        }

        //Получение баланса счёта
        public decimal GetBalance(string accountNumber)
        {
            if (accounts.TryGetValue(accountNumber, out var account))
            {
                return account.Balance;
            }
            else
            {
                throw new KeyNotFoundException("Аккаунт не найден");
            }
        }
    }
}

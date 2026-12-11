using tumakov10.BankAccounts;

namespace tumakov10.FactoryBankAccounts
{
    public class FactoryBankAccount
    {
        private Dictionary<string, BankAccount> accounts = new Dictionary<string, BankAccount>();

        
        public void CreateAccount(string accountNumber, string ownerName)
        {

            var account = new BankAccount(accountNumber, ownerName);
            if (!accounts.ContainsKey(accountNumber))
            { 
                accounts.Add(accountNumber, account);
            }
        }

        
        public void CreateAccount(string accountNumber, string ownerName, decimal myBalance)
        {
            var account = new BankAccount(accountNumber, ownerName, myBalance);
            if (!accounts.ContainsKey(accountNumber))
            {
                accounts.Add(accountNumber, account);
            }
        }
        
        public bool CloseAccount(string accountNumber)
        {
            return accounts.Remove(accountNumber);
        }

        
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

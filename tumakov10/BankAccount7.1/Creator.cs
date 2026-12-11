
namespace tumakov10.BankAccount7._1
{
    public class Creator // фабрика
    {
        private static readonly Dictionary<string, MyBankAccount> accounts = new Dictionary<string, MyBankAccount>();
        private Creator() { }

        //Метод для создания нового счёта
        public static MyBankAccount CreateAccount(decimal initialBalance, string ownerName)
        {
            MyBankAccount account = new MyBankAccount(initialBalance, ownerName);
            accounts.Add(account.AccountNumber, account);
            return account;
        }

        //Метод для удаления счёта по его уникальному номеру
        public static bool RemoveAccount(string accountNumber)
        {
            return accounts.Remove(accountNumber);
        }


    }
}

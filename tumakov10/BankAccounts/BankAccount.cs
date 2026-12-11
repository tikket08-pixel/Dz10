namespace tumakov10.BankAccounts
{
    public class BankAccount
    {
        public string AccountNumber { get;set; }
        public string OwnerName { get;set; }
        public decimal Balance { get; set; }
        internal BankAccount(string accountNumber, string ownerName)
        {
            AccountNumber = accountNumber;  
            OwnerName = ownerName;
            Balance = 0m;
        }
        internal BankAccount(string accountNumber, string ownerName, decimal myBalance)
        {
            AccountNumber = accountNumber;
            OwnerName = ownerName;
            Balance = myBalance;
        }
    }
}

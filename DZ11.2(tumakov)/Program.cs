using System;
using tumakov10.DZ11._2;
namespace MyApp
{
    public class Program
    {
        static void Main(string[] args)
        {
            MyBankAccount firstAccount = Creator.CreateAccount(1000m, "Иван Иванов");
            MyBankAccount secondAccount = Creator.CreateAccount(500m, "Анна Петрова");

            firstAccount.ShowAccountDetails();
            secondAccount.ShowAccountDetails();

            firstAccount.Deposit(500m);     
            firstAccount.Transfer(secondAccount, 800m);   

            firstAccount.ShowAccountDetails(); 
            secondAccount.ShowAccountDetails();
        }
    }
    
}

using System.Collections;
using Tumakov.Enums;

namespace Tumakov.Classes
{
    public class BankFactory
    {
        // Хеш-таблица для хранения счетов
        private Hashtable accounts = new Hashtable();

        public int CreateAccount(double balance, AccountType type)
        {
            BankAccount newAccount = new BankAccount(balance, type);
            int number = newAccount.GetAccountNumber();
            accounts.Add(number, newAccount);
            return number;
        }

        public int CreateAccount(double balance)
        {
            BankAccount newAccount = new BankAccount(balance);
            int number = newAccount.GetAccountNumber();
            accounts.Add(number, newAccount);
            return number;
        }

        public int CreateAccount(AccountType type)
        {
            BankAccount newAccount = new BankAccount(type);
            int number = newAccount.GetAccountNumber();
            accounts.Add(number, newAccount);
            return number;
        }

        public void CloseAccount(int accountNumber)
        {
            if (accounts.ContainsKey(accountNumber))
            {
                accounts.Remove(accountNumber);
            }
        }

        public BankAccount GetAccount(int number)
        {
            return (BankAccount)accounts[number];
        }
    }
}

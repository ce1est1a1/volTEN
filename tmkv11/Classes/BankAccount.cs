using System.Collections;
using Tumakov.Enums;

namespace Tumakov.Classes
{
    public class BankAccount
    {
        private int accountNumber;
        private double balance;
        private AccountType accountType;
        private Queue transactions = new Queue();

        private static int nextNumber = 1000;

        internal BankAccount(double startBalance, AccountType type)
        {
            GenerateAccountNumber();
            this.balance = startBalance;
            this.accountType = type;
        }

        internal BankAccount(double startBalance)
        {
            GenerateAccountNumber();
            this.balance = startBalance;
            this.accountType = AccountType.Current;
        }

        internal BankAccount(AccountType type)
        {
            GenerateAccountNumber();
            this.balance = 0;
            this.accountType = type;
        }

        // Методы
        public void Deposit(double amount)
        {
            if (amount > 0)
            {
                this.balance = this.balance + amount;
                BankTransaction transaction = new BankTransaction(amount);
                this.transactions.Enqueue(transaction);
            }
        }

        public void Withdraw(double amount)
        {
            if (this.balance >= amount && amount > 0)
            {
                this.balance = this.balance - amount;
                BankTransaction transaction = new BankTransaction(-amount);
                this.transactions.Enqueue(transaction);
            }
        }

        public int GetAccountNumber()
        {
            return this.accountNumber;
        }

        public double GetBalance()
        {
            return this.balance;
        }

        public void PrintInfo()
        {
            Console.WriteLine("Счёт №: " + this.accountNumber);
            Console.WriteLine("Тип: " + this.accountType);
            Console.WriteLine("Баланс: " + this.balance);
        }

        private void GenerateAccountNumber()
        {
            this.accountNumber = nextNumber;
            nextNumber = nextNumber + 1;
        }

        // Переопределение операторов для Тумаков 12 (можно оставить здесь сразу)
        public static bool operator ==(BankAccount a, BankAccount b)
        {
            if (ReferenceEquals(a, b)) return true;
            if ((object)a == null || (object)b == null) return false;
            return a.accountNumber == b.accountNumber && a.balance == b.balance && a.accountType == b.accountType;
        }

        public static bool operator !=(BankAccount a, BankAccount b)
        {
            return !(a == b);
        }

        public override bool Equals(object obj)
        {
            if (obj is BankAccount)
            {
                BankAccount other = (BankAccount)obj;
                return this == other;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return this.accountNumber.GetHashCode();
        }

        public override string ToString()
        {
            return "Счет " + this.accountNumber + ", Баланс: " + this.balance + ", Тип: " + this.accountType;
        }
    }
}

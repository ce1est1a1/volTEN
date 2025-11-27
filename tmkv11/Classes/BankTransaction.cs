namespace Tumakov.Classes
{
    public class BankTransaction
    {
        public readonly DateTime TransactionTime;
        public readonly double Amount;

        public BankTransaction(double amount)
        {
            Amount = amount;
            TransactionTime = DateTime.Now;
        }
    }
}

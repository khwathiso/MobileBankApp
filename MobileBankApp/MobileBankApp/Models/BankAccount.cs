using MobileBankApp.Interfaces;

namespace MobileBankApp.Models
{
   abstract class BankAccount : ITransaction
    {
    public string AccountHolder { get; set; }
        public double Balance { get; set; }
        public abstract void Deposit(double amount);
        public abstract void Withdraw(double amount);
    }
}

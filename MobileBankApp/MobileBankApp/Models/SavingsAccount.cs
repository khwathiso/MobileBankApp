using System;
using MobileBankApp.Enums;

namespace MobileBankApp.Models
{
    class SavingsAccount : BankAccount
    {
        public AccountType Type { get; set; }

        // Constructor
        public SavingsAccount(string name, double balance)
        {
            AccountHolder = name;
            Balance = balance;
            Type = AccountType.Savings;
        }

        public override void Deposit(double amount)
        {
            Balance += amount;
            Console.WriteLine($"Deposited R{amount}");
        }

        public override void Withdraw(double amount)
        {
            if (amount > Balance)
                throw new Exception("Your account has insufficient funds");

            Balance -= amount;
            Console.WriteLine($"Withdrawn R{amount}");
        }
    }
}

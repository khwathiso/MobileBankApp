using System;
using MobileBankApp.Models;
using MobileBankApp.Services;

class Program
{
    static BankAccount account = null;

    static void Main()
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine("\n===== MOBILE BANK APP =====");
            Console.WriteLine("1. Create Account");
            Console.WriteLine("2. Deposit");
            Console.WriteLine("3. Withdraw");
            Console.WriteLine("4. Check Balance");
            Console.WriteLine("5. Exit");
            Console.Write("Choose option: ");

            string choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        CreateAccount();
                        break;

                    case "2":
                        Deposit();
                        break;

                    case "3":
                        Withdraw();
                        break;

                    case "4":
                        ShowBalance();
                        break;

                    case "5":
                        running = false;
                        break;

                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }

    //////////////////////////////////////////////////
    // CREATE ACCOUNT
    //////////////////////////////////////////////////
    static void CreateAccount()
    {
        Console.Write("Enter name: ");
        string name = Console.ReadLine();

        Console.Write("Enter starting balance: ");
        double balance = Convert.ToDouble(Console.ReadLine());

        account = new SavingsAccount(name, balance);

        Console.WriteLine("Account created successfully!");
    }

    //////////////////////////////////////////////////
    // DEPOSIT
    //////////////////////////////////////////////////
    static void Deposit()
    {
        CheckAccount();

        Console.Write("Amount to deposit: ");
        double amount = Convert.ToDouble(Console.ReadLine());

        account.Deposit(amount);

        Save();
    }

    //////////////////////////////////////////////////
    // WITHDRAW
    //////////////////////////////////////////////////
    static void Withdraw()
    {
        CheckAccount();

        Console.Write("Amount to withdraw: ");
        double amount = Convert.ToDouble(Console.ReadLine());

        account.Withdraw(amount);

        Save();
    }

    //////////////////////////////////////////////////
    // SHOW BALANCE
    //////////////////////////////////////////////////
    static void ShowBalance()
    {
        CheckAccount();

        Console.WriteLine($"Current Balance: R{account.Balance}");
    }

    //////////////////////////////////////////////////
    // SAVE TO FILE
    //////////////////////////////////////////////////
    static void Save()
    {
        FileService.SaveTransaction(
            $"{account.AccountHolder} balance: R{account.Balance}");
    }

    //////////////////////////////////////////////////
    // CHECK IF ACCOUNT EXISTS
    //////////////////////////////////////////////////
    static void CheckAccount()
    {
        if (account == null)
            throw new Exception("Create account first!");
    }
}

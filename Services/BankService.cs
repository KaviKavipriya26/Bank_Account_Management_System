using System;
using System.Collections.Generic;
using System.Linq;
using BankAccountManagementSystem.Models;

namespace BankAccountManagementSystem.Services
{
    public class BankService
    {
        private readonly List<BankAccount> accounts;
        private int nextAccountNumber = 100001;


        public BankService()
        {
            accounts = new List<BankAccount>();
        }

        public BankAccount? CreateAccount(
            string holderName,
            decimal initialBalance) // accept the 2 parametter from the account creation
        {
            if (string.IsNullOrWhiteSpace(holderName))
            {
                Console.WriteLine("Holder name cannot be empty.");
                return null;
            }
            if (initialBalance < 0)
            {
                Console.WriteLine("Initial balance cannot be negative.");
                return null;
            }
            string accountNumber = nextAccountNumber.ToString();
            nextAccountNumber++;
            BankAccount account = new BankAccount(  // this is calling and creating BankAccount class from moule folder
                accountNumber,
                holderName,
                initialBalance
            );
            accounts.Add(account);
            Console.WriteLine("\nAccount created successfully!");
            account.DisplayAccountDetails();
            return account;
        }

        public BankAccount? FindAccount(string accountNumber)
        {
            return accounts.FirstOrDefault(
                account => account.AccountNumber.Equals(
                    accountNumber,
                    StringComparison.OrdinalIgnoreCase
                )
            );
        }

        public void DisplayAllAccounts()
        {
            Console.WriteLine("\n========== ALL BANK ACCOUNTS ==========");
            if (accounts.Count == 0)
            {
                Console.WriteLine("No accounts found.");
                return;
            }
            foreach (BankAccount account in accounts)
            {
                account.DisplayAccountDetails();
            }
        }
    }
}

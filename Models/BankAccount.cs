
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace BankAccountManagementSystem.Models
{
    public class BankAccount
    {
        public string AccountNumber { get; private set; } = string.Empty;
        public string HolderName { get; private set; } = string.Empty;
        public decimal Balance { get; private set; }
        public List<Transaction> Transactions { get; private set; } = new();

        // Required for JSON deserialization
        [JsonConstructor]
        public BankAccount(
            string accountNumber,
            string holderName,
            decimal balance)
            
        {
            AccountNumber = accountNumber;
            HolderName = holderName;
            Balance = balance;
        }

        public void AddMoney(decimal amount)
        {
            Balance += amount;
        }

        public void DeductMoney(decimal amount)
        {
            Balance -= amount;
        }

        public void AddTransaction(Transaction transaction)
        {
            Transactions.Add(transaction);
        }

        public void DisplayAccountDetails()
        {
            Console.WriteLine("\n========== ACCOUNT DETAILS ==========");
            Console.WriteLine($"Account Number : {AccountNumber}");
            Console.WriteLine($"Holder Name    : {HolderName}");
            Console.WriteLine($"Current Balance: {Balance:C}");
            Console.WriteLine("=====================================");
        }
    }
}

using System;
using System.Collections.Generic;
using BankAccountManagementSystem.Models;

namespace BankAccountManagementSystem.Models
{
    public class BankAccount
    {
        public string AccountNumber { get; private set; }
        public string HolderName { get; private set; }
        public decimal Balance { get; private set; }
        public List<Transaction> Transactions { get; private set; }
        public BankAccount(
            string accountNumber,
            string holderName,
            decimal initialBalance)
        {
            AccountNumber = accountNumber;
            HolderName = holderName;
            Balance = initialBalance;
            Transactions = new List<Transaction>();
            Transactions.Add(new Transaction(
                "Account Created",
                initialBalance,
                "Initial account balance"
            ));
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

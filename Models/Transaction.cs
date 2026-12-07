using System;

namespace BankAccountManagementSystem.Models
{ 
    public class Transaction
    {  
        public DateTime TransactionDate { get; set; }
        public string TransactionType { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; }
        public Transaction(
            string transactionType,
            decimal amount,
            string description)
        {
            TransactionDate = DateTime.Now;
            TransactionType = transactionType;
            Amount = amount;
            Description = description;
        }
        // Displays transaction details in a formatted layout.
        public void DisplayTransaction()
        {
            Console.WriteLine(
                $"{TransactionDate,-22} " +
                $"{TransactionType,-18} " +
                $"{Amount,12:C} " +
                $"{Description}"
            );
        }
    }
}

using System;
using BankAccountManagementSystem.Models;

namespace BankAccountManagementSystem.Services
{
    public class AccountService
    {
        public void Deposit(BankAccount account, decimal amount)
        {
            if (account == null)
            {
                Console.WriteLine("Account not found.");
                return;
            }
            if (amount <= 0)
            {
                Console.WriteLine("Deposit amount must be greater than zero.");
                return;
            }
            account.AddMoney(amount);
            account.AddTransaction(new Transaction(
                "Deposit",
                amount,
                "Money deposited"
            ));
            Console.WriteLine("\nDeposit successful!");
            Console.WriteLine($"New Balance: {account.Balance:C}");
        }
        // Processes money withdrawals after validating the account balance.
        public void Withdraw(BankAccount account, decimal amount)
        {
            if (account == null)
            {
                Console.WriteLine("Account not found.");
                return;
            }
            if (amount <= 0)
            {
                Console.WriteLine("Withdrawal amount must be greater than zero.");
                return;
            }
            if (amount > account.Balance)
            {
                Console.WriteLine("Insufficient balance!");
                return;
            }
            account.DeductMoney(amount);
            account.AddTransaction(new Transaction(
                "Withdrawal",
                amount,
                "Money withdrawn"
            ));
            Console.WriteLine("\nWithdrawal successful!");
            Console.WriteLine($"Remaining Balance: {account.Balance:C}");
        }
        // Transfers money between two bank accounts and records both transactions.
        public void Transfer(
            BankAccount sender,
            BankAccount receiver,
            decimal amount)
        {
            if (sender == null || receiver == null)
            {
                Console.WriteLine("Invalid sender or receiver account.");
                return;
            }
            if (sender == receiver)
            {
                Console.WriteLine("Cannot transfer money to the same account.");
                return;
            }
            if (amount <= 0)
            {
                Console.WriteLine("Transfer amount must be greater than zero.");
                return;
            }
            if (amount > sender.Balance)
            {
                Console.WriteLine("Insufficient balance for transfer.");
                return;
            }
            sender.DeductMoney(amount);
            receiver.AddMoney(amount);
            sender.AddTransaction(new Transaction(
                "Transfer Sent",
                amount,
                $"Transferred to {receiver.AccountNumber}"
            ));
            receiver.AddTransaction(new Transaction(
                "Transfer Received",
                amount,
                $"Received from {sender.AccountNumber}"
            ));
            Console.WriteLine("\nTransfer completed successfully!");
            Console.WriteLine($"Sender Balance: {sender.Balance:C}");
            Console.WriteLine($"Receiver Balance: {receiver.Balance:C}");
        }
        public void DisplayTransactionHistory(BankAccount account)
        {
            if (account == null)
            {
                Console.WriteLine("Account not found.");
                return;
            }
            Console.WriteLine("\n================ TRANSACTION HISTORY ================");
            Console.WriteLine(
                $"{"Date",-22} {"Type",-18} {"Amount",12} Description"
            );
            Console.WriteLine(new string('-', 90));
            if (account.Transactions.Count == 0)
            {
                Console.WriteLine("No transactions available.");
                return;
            }
            foreach (Transaction transaction in account.Transactions)
            {
                transaction.DisplayTransaction();
            }
            Console.WriteLine(new string('-', 90));
        }
    }
}


using System;
using System.Linq;
using BankAccountManagementSystem.Models;

namespace BankAccountManagementSystem.Services
{
    public class AccountService
    {
        public void Deposit(BankAccount account, decimal amount)
        {
            if (account == null)
            {
                throw new AccountNotFoundException(
                    "Account not found."
                );
            }

            if (amount <= 0)
            {
                throw new InvalidAmountException(
                    "Deposit amount must be greater than zero."
                );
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

        public void Withdraw(BankAccount account, decimal amount)
        {
            if (account == null)
            {
                throw new AccountNotFoundException(
                    "Account not found."
                );
            }

            if (amount <= 0)
            {
                throw new InvalidAmountException(
                    "Withdrawal amount must be greater than zero."
                );
            }

            if (amount > account.Balance)
            {
                throw new InsufficientBalanceException(
                    "Insufficient balance!"
                );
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

        public void Transfer(
            BankAccount sender,
            BankAccount receiver,
            decimal amount)
        {
            if (sender == null || receiver == null)
            {
                throw new AccountNotFoundException(
                    "Sender or receiver account not found."
                );
            }

            if (sender == receiver)
            {
                throw new BankingOperationException(
                    "Cannot transfer money to the same account."
                );
            }

            if (amount <= 0)
            {
                throw new InvalidAmountException(
                    "Transfer amount must be greater than zero."
                );
            }

            if (amount > sender.Balance)
            {
                throw new InsufficientBalanceException(
                    "Insufficient balance for transfer."
                );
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
                throw new AccountNotFoundException(
                    "Account not found."
                );
            }

            Console.WriteLine(
                "\n================ TRANSACTION HISTORY ================"
            );

            Console.WriteLine(
                $"{"Date",-22} {"Type",-18} {"Amount",12} Description"
            );

            Console.WriteLine(new string('-', 90));

            // LINQ projection and ordering.
            var transactions = account.Transactions
                .OrderByDescending(
                    transaction => transaction.TransactionDate
                )
                .ToList();

            if (!transactions.Any())
            {
                Console.WriteLine("No transactions available.");
                return;
            }

            transactions.ForEach(
                transaction => transaction.DisplayTransaction()
            );

            Console.WriteLine(new string('-', 90));
        }
    }
}

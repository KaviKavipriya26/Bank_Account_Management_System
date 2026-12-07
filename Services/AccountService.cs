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
    }
}
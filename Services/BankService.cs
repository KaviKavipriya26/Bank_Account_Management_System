
using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using BankAccountManagementSystem.Models;
using BankAccountManagementSystem.Helpers;
using BankAccountManagementSystem.Services;

namespace BankAccountManagementSystem.Services
{
    public class BankService
    {
        private readonly IRepository<BankAccount> accountRepository;

        private int nextAccountNumber = 100001;

        public BankService()
        {
            string filePath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "Data",
                "accounts.json"
            );

            accountRepository =
                new GenericRepository<BankAccount>(filePath);

            var accounts = accountRepository.GetAll();

            if (accounts.Any())
            {
                nextAccountNumber = accounts
                    .Select(a => int.Parse(a.AccountNumber))
                    .Max() + 1;
            }
        }

        public BankAccount CreateAccount(
            string holderName,
            decimal initialBalance)
        {
            if (string.IsNullOrWhiteSpace(holderName))
            {
                throw new BankingOperationException(
                    "Account holder name cannot be empty."
                );
            }

            if (initialBalance < 0)
            {
                throw new InvalidAmountException(
                    "Initial balance cannot be negative."
                );
            }

            string accountNumber = nextAccountNumber.ToString();
            nextAccountNumber++;

            BankAccount account = new BankAccount(
                accountNumber,
                holderName,
                initialBalance
            );

            accountRepository.Add(account);

            Console.WriteLine("\nAccount created successfully!");

            account.DisplayAccountDetails();

            return account;
        }

        // Lambda expression is used to find an account.
        public BankAccount? FindAccount(string accountNumber)
        {
            return accountRepository.Find(
                account => account.AccountNumber.Equals(
                    accountNumber,
                    StringComparison.OrdinalIgnoreCase
                )
            );
        }

        public IEnumerable<BankAccount> GetAllAccounts()
        {
            return accountRepository.GetAll();
        }

        public void DisplayAllAccounts()
        {

            // LINQ sorting.
            var accounts = accountRepository.GetAll()
                .Where(account =>
                !string.IsNullOrWhiteSpace(account.AccountNumber) &&
                !string.IsNullOrWhiteSpace(account.HolderName))
            .GroupBy(account => account.AccountNumber)
            .Select(group => group.First())
            .OrderBy(account => account.HolderName)
            .ToList();

            if (!accounts.Any())
            {
                Console.WriteLine("No accounts found.");
                return;
            }

            accounts.ToList().ForEach(
                account => account.DisplayAccountDetails()
            );
        }

        public void DisplayAccountAnalytics()
        {
            var accounts = accountRepository.GetAll();

            if (!accounts.Any())
            {
                Console.WriteLine("No accounts available.");
                return;
            }

            Console.WriteLine("\n========== ACCOUNT ANALYTICS ==========");

            // Filtering using extension method.
            var filteredAccounts =
                accounts.FilterByMinimumBalance(1000);

            Console.WriteLine("\nAccounts with balance >= 1000:");

            foreach (var account in filteredAccounts)
            {
                Console.WriteLine(
                    $"{account.HolderName} - {account.Balance:C}"
                );
            }

            // Sorting using lambda and LINQ.
            Console.WriteLine("\nAccounts sorted by balance:");

            var sortedAccounts = accounts
                .OrderByDescending(account => account.Balance);

            foreach (var account in sortedAccounts)
            {
                Console.WriteLine(
                    $"{account.HolderName} - {account.Balance:C}"
                );
            }

            // Grouping accounts by the first letter of holder name.
            Console.WriteLine("\nAccounts grouped by holder name:");

            var groupedAccounts = accounts
                .GroupBy(account =>
                    account.HolderName.Substring(0, 1).ToUpper());

            foreach (var group in groupedAccounts)
            {
                Console.WriteLine($"\nGroup: {group.Key}");

                foreach (var account in group)
                {
                    Console.WriteLine(account.HolderName);
                }
            }

            // Projection using Select.
            Console.WriteLine("\nAccount Summary:");

            var accountSummary = accounts.Select(account => new
            {
                account.AccountNumber,
                account.HolderName,
                account.Balance
            });

            foreach (var item in accountSummary)
            {
                Console.WriteLine(
                    $"{item.AccountNumber} | " +
                    $"{item.HolderName} | {item.Balance:C}"
                );
            }

            // Aggregation using Sum, Count and Average.
            decimal totalBalance = accounts.Sum(
                account => account.Balance
            );

            int totalAccounts = accounts.Count();

            decimal averageBalance = accounts.Average(
                account => account.Balance
            );

            Console.WriteLine("\n========== SUMMARY ==========");
            Console.WriteLine($"Total Accounts : {totalAccounts}");
            Console.WriteLine($"Total Balance  : {totalBalance:C}");
            Console.WriteLine($"Average Balance: {averageBalance:C}");
        }

        
        public void SearchAccount(string searchTerm)
        {
            var accounts = accountRepository.GetAll();

            var results = accounts
                .Where(a =>
                a.AccountNumber.Contains(
                    searchTerm,
                    StringComparison.OrdinalIgnoreCase
                )
                ||
                a.HolderName.Contains(
                    searchTerm,
                    StringComparison.OrdinalIgnoreCase
                ))
                .ToList();

            if (!results.Any())
            {
                Console.WriteLine("No matching account found.");
                return;
            }

            Console.WriteLine("\n========== SEARCH RESULTS ==========");

            foreach (var account in results)
            {
                 account.DisplayAccountDetails();
            }
        }

    }
}

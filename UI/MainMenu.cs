using System;
using BankAccountManagementSystem.Models;
using BankAccountManagementSystem.Services;
using BankAccountManagementSystem.Helpers;

namespace BankAccountManagementSystem.UI
{
    public class MainMenu
    {
        private readonly BankService bankService;
        private readonly AccountService accountService;
        public MainMenu() // constructor
        {
            bankService = new BankService();
            accountService = new AccountService();
        }
        
        public void DisplayMenu()
        {
            bool running = true;
            while (running)
            {
                Console.Clear();
                Console.WriteLine("========================================");
                Console.WriteLine("       BANK ACCOUNT MANAGEMENT SYSTEM");
                Console.WriteLine("========================================");
                Console.WriteLine("1. Create Bank Account");
                Console.WriteLine("2. Deposit Money");
                Console.WriteLine("3. Withdraw Money");
                Console.WriteLine("4. Transfer Money");
                Console.WriteLine("5. Check Account Balance");
                Console.WriteLine("6. View Transaction History");
                Console.WriteLine("7. Display All Accounts");
                Console.WriteLine("8. Exit");
                Console.WriteLine("========================================");

                int choice = InputValidator.ReadMenuChoice();
                switch (choice)
                {
                    case 1:
                        CreateAccount();
                        break;
                    case 2:
                        DepositMoney();
                        break;
                    case 3:
                        WithdrawMoney();
                        break;
                    case 4:
                        TransferMoney();
                        break;
                    case 5:
                        CheckBalance();
                        break;
                    case 6:
                        ViewTransactionHistory();
                        break;
                    case 7:
                        bankService.DisplayAllAccounts();
                        break;
                    case 8:
                        Console.WriteLine(
                            "Thank you for using our banking system!"
                        );
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Invalid menu choice.");
                        break;
                }
                if (running)
                {
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
                }
            }
        }

<<<<<<< HEAD
        private void CreateAccount()
        {
            Console.WriteLine("\n========== CREATE ACCOUNT ==========");
            string holderName =
                InputValidator.ReadRequiredString(
                    "Enter Account Holder Name: "
                );
            decimal initialBalance =
                InputValidator.ReadAmount(
                    "Enter Initial Deposit: "
                );
            BankAccount? account = bankService.CreateAccount(
                holderName,
                initialBalance
            );
            if (account == null)
            {
                Console.WriteLine("Account creation failed.");
            }
        }

        private void DepositMoney()
        {
            Console.WriteLine("\n========== DEPOSIT MONEY ==========");
            BankAccount? account = GetAccount();
            if (account == null)
                return;
            decimal amount =
                InputValidator.ReadAmount(
                    "Enter Deposit Amount: "
                );
            accountService.Deposit(account, amount);
        }

        // Collects withdrawal details and processes the withdrawal operation.
        private void WithdrawMoney()
        {
            Console.WriteLine("\n========== WITHDRAW MONEY ==========");
            BankAccount? account = GetAccount();
            if (account == null)
                return;
            decimal amount =
                InputValidator.ReadAmount(
                    "Enter Withdrawal Amount: "
                );
            accountService.Withdraw(account, amount);
        }







        private BankAccount? GetAccount()
        {
            string accountNumber =
                InputValidator.ReadRequiredString(
                    "Enter Account Number: "
                );
            BankAccount? account =
                bankService.FindAccount(accountNumber);
            if (account == null)
            {
                Console.WriteLine("Account not found.");
            }
            return account;
        }


=======
        private void TransferMoney()
        {
            Console.WriteLine("\n========== TRANSFER MONEY ==========");
            Console.WriteLine("Sender Account Details:");
            BankAccount? sender = GetAccount();
            if (sender == null)
                return;
            Console.WriteLine("\nReceiver Account Details:");
            string receiverNumber =
                InputValidator.ReadRequiredString(
                    "Enter Receiver Account Number: "
                );
            BankAccount? receiver =
                bankService.FindAccount(receiverNumber);
            if (receiver == null)
            {
                Console.WriteLine("Receiver account not found.");
                return;
            }
            decimal amount =
                InputValidator.ReadAmount(
                    "Enter Transfer Amount: "
                );
            accountService.Transfer(sender, receiver, amount);
        }

        
        private void CheckBalance()
        {
            Console.WriteLine("\n========== CHECK BALANCE ==========");
            BankAccount? account = GetAccount();
            if (account != null)
            {
                account.DisplayAccountDetails();
            }
        }
        
        private void ViewTransactionHistory()
        {
            Console.WriteLine("\n========== TRANSACTION HISTORY ==========");
            BankAccount? account = GetAccount();
            if (account != null)
            {
                accountService.DisplayTransactionHistory(account);
            }
        }

>>>>>>> f4/account-services
    }
}
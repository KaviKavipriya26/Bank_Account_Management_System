
using System;
using System.Threading.Tasks;
using BankAccountManagementSystem.Models;
using BankAccountManagementSystem.Services;
using BankAccountManagementSystem.Helpers;
using System.Net.Http;

namespace BankAccountManagementSystem.UI
{
    public class MainMenu
    {
        private readonly BankService bankService;
        private readonly AccountService accountService;
        private readonly UserApiService userApiService;
        public MainMenu(
            BankService bankService,
            AccountService accountService,
            UserApiService userApiService)
        {
            this.bankService = bankService;
            this.accountService = accountService;
            this.userApiService = userApiService;
        }
        public async Task DisplayMenuAsync()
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
                Console.WriteLine("8. Account Analytics (LINQ)");
                Console.WriteLine("9. Search Bank Account");
                Console.WriteLine("10. Fetch External Users (API)");
                Console.WriteLine("11. Exit");
                Console.WriteLine("========================================");

                int choice = InputValidator.ReadMenuChoice();

                try
                {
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
                            bankService.DisplayAccountAnalytics();
                            break;
                        
                        case 9:
                            SearchAccount();
                            break;
                        case 10:
                            await FetchExternalUsersAsync();
                            break;

                        case 11:
                            Console.WriteLine(
                                "Thank you for using our banking system!"
                            );
                            running = false;
                            break;

                        default:
                            Console.WriteLine("Invalid menu choice.");
                            break;
                    }
                }
                catch (AccountNotFoundException ex)
                {
                    Console.WriteLine($"\nAccount Error: {ex.Message}");
                }
                catch (InsufficientBalanceException ex)
                {
                    Console.WriteLine($"\nBalance Error: {ex.Message}");
                }
                catch (InvalidAmountException ex)
                {
                    Console.WriteLine($"\nAmount Error: {ex.Message}");
                }
                catch (BankingOperationException ex)
                {
                    Console.WriteLine($"\nBanking Error: {ex.Message}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine(
                        $"\nUnexpected Error: {ex.Message}"
                    );
                }
                finally
                {
                    Console.WriteLine("\nOperation processing completed.");
                }

                if (running)
                {
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
                }
            }
        }

    
        private void CreateAccount()
        {
            Console.WriteLine("\n========== CREATE ACCOUNT ==========");

            string holderName =
                InputValidator.ReadRequiredString("Enter Account Holder Name: ");

            AccountValidator.ValidateAccountName(holderName);

            decimal initialBalance =
                InputValidator.ReadAmount("Enter Initial Deposit: ");

            AccountValidator.ValidateInitialBalance(initialBalance);

            bankService.CreateAccount(holderName, initialBalance);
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
                throw new AccountNotFoundException(
                    "Account not found."
                );
            }

            return account;
        }
        private void TransferMoney()
        {
            Console.WriteLine("\n========== TRANSFER MONEY ==========");

            Console.WriteLine("Sender Account Details:");
            BankAccount? sender = GetAccount()!;
            Console.WriteLine("\nReceiver Account Details:");
            BankAccount? receiver = GetAccount()!;
            decimal amount =
                InputValidator.ReadAmount(
                    "Enter Transfer Amount: "
                );

            accountService.Transfer(
                sender,
                receiver,
                amount
            );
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
            Console.WriteLine(
                "\n========== TRANSACTION HISTORY =========="
            );

            BankAccount? account = GetAccount()!;
            
            
            accountService.DisplayTransactionHistory(account);
            
        }

        private void SearchAccount()
        {
            Console.WriteLine("\n========== SEARCH ACCOUNT ==========");

            string searchTerm =
                InputValidator.ReadRequiredString("Enter Account Number or Holder Name: ");

            bankService.SearchAccount(searchTerm);
        }
        
        // Fetch users asynchronously from JSONPlaceholder.
        
        private async Task FetchExternalUsersAsync()
        {
            Console.WriteLine("\n========== EXTERNAL CUSTOMER DATA ==========");

            ApiResponse<System.Collections.Generic.List<ApiUser>> result =
            await userApiService.GetUsersAsync();

        if (!result.IsSuccess)
        {
            Console.WriteLine($"API Error: {result.ErrorMessage}");
            return;
        }

        if (result.Data == null || result.Data.Count == 0)
        {
         Console.WriteLine("No external users found.");
            return;
        }

        foreach (ApiUser user in result.Data)
        {
            Console.WriteLine("\n========================================");
            Console.WriteLine($"User ID       : {user.Id}");
            Console.WriteLine($"Name          : {user.Name}");
            Console.WriteLine($"Username      : {user.Username}");
            Console.WriteLine($"Email         : {user.Email}");

            Console.WriteLine("\n--- Address Details ---");

            Console.WriteLine($"Street        : {user.Address?.Street}");
            Console.WriteLine($"Suite         : {user.Address?.Suite}");
            Console.WriteLine($"City          : {user.Address?.City}");
            Console.WriteLine($"Zipcode       : {user.Address?.Zipcode}");

            Console.WriteLine("\n--- Geo Location ---");

            Console.WriteLine($"Latitude      : {user.Address?.Geo?.Lat}");
            Console.WriteLine($"Longitude     : {user.Address?.Geo?.Lng}");

            Console.WriteLine("\n--- Contact Details ---");

            Console.WriteLine($"Phone         : {user.Phone}");
            Console.WriteLine($"Website       : {user.Website}");

            Console.WriteLine("\n--- Company Details ---");

            Console.WriteLine($"Company Name  : {user.Company?.Name}");
            Console.WriteLine($"Catch Phrase  : {user.Company?.CatchPhrase}");
            Console.WriteLine($"Business      : {user.Company?.Bs}");

            Console.WriteLine("========================================");
        }

        Console.WriteLine($"\nTotal external users: {result.Data.Count}");
        }

    }
}

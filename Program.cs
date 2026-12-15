
using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using BankAccountManagementSystem.UI;
using BankAccountManagementSystem.Services;
using BankAccountManagementSystem.Models;

namespace BankAccountManagementSystem
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            using HttpClient httpClient = new HttpClient();

            string filePath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "Data",
                "accounts.json"
            );

            IRepository<BankAccount> repository =
                new GenericRepository<BankAccount>(filePath);

            BankService bankService =
                new BankService(repository);

            AccountService accountService =
                new AccountService(repository);

            UserApiService userApiService =
                new UserApiService(httpClient);

            MainMenu mainMenu = new MainMenu(
                bankService,
                accountService,
                userApiService
            );

            await mainMenu.DisplayMenuAsync();
        }
    }
}

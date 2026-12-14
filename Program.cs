
using System;
using System.Net.Http;
using System.Threading.Tasks;
using BankAccountManagementSystem.UI;
using BankAccountManagementSystem.Services;

namespace BankAccountManagementSystem
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            using HttpClient httpClient = new HttpClient();

            BankService bankService = new BankService();
            AccountService accountService = new AccountService();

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

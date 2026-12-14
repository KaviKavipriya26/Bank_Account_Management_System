
using System.Collections.Generic;
using System.Linq;
using BankAccountManagementSystem.Models;

namespace BankAccountManagementSystem.Helpers
{
    public static class AccountExtensions
    {
        public static IEnumerable<BankAccount> FilterByMinimumBalance(
            this IEnumerable<BankAccount> accounts,
            decimal minimumBalance)
        {
            return accounts.Where(
                account => account.Balance >= minimumBalance
            );
        }
    }
}

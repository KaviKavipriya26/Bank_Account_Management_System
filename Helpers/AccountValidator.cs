
using System;
using System.Text.RegularExpressions;

namespace BankAccountManagementSystem.Helpers
{
    public static class AccountValidator
    {
        public static bool IsValidName(string name)
        {
            return !string.IsNullOrWhiteSpace(name)
                && name.Trim().Length >= 3
                && Regex.IsMatch(name, @"^[a-zA-Z ]+$");
        }

        public static bool IsValidInitialBalance(decimal balance)
        {
            return balance > 0;
        }

        public static void ValidateAccountName(string name)
        {
            if (!IsValidName(name))
            {
                throw new ArgumentException(
                    "Name must contain at least 3 letters and no numbers."
                );
            }
        }

        public static void ValidateInitialBalance(decimal balance)
        {
            if (!IsValidInitialBalance(balance))
            {
                throw new ArgumentException(
                    "Initial deposit must be greater than zero."
                );
            }
        }
    }
}

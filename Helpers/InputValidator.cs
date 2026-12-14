
using System;

namespace BankAccountManagementSystem.Helpers
{
    public static class InputValidator
    {
        public static string ReadRequiredString(string message)
        {
            while (true)
            {
                Console.Write(message);

                string input = Console.ReadLine() ?? "";

                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input.Trim();
                }

                Console.WriteLine(
                    "Input cannot be empty. Try again."
                );
            }
        }

        public static decimal ReadAmount(string message)
        {
            while (true)
            {
                Console.Write(message);

                string input = Console.ReadLine() ?? "";

                if (decimal.TryParse(input, out decimal amount)
                    && amount >= 0)
                {
                    return amount;
                }

                Console.WriteLine(
                    "Please enter a valid non-negative amount."
                );
            }
        }

        public static int ReadMenuChoice()
        {
            while (true)
            {
                Console.Write("\nEnter your choice: ");

                string input = Console.ReadLine() ?? "";

                if (int.TryParse(input, out int choice))
                {
                    return choice;
                }

                Console.WriteLine(
                    "Invalid choice. Enter a number."
                );
            }
        }
    }
}

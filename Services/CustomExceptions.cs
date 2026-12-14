
using System;

namespace BankAccountManagementSystem.Services
{
    public class BankingOperationException : Exception
    {
        public BankingOperationException(string message)
            : base(message) { }
    }

    public class AccountNotFoundException : BankingOperationException
    {
        public AccountNotFoundException(string message)
            : base(message) { }
    }

    public class InvalidAmountException : BankingOperationException
    {
        public InvalidAmountException(string message)
            : base(message) { }
    }

    public class InsufficientBalanceException : BankingOperationException
    {
        public InsufficientBalanceException(string message)
            : base(message) { }
    }

    public class ApiException : Exception
    {
        public ApiException(string message)
            : base(message) { }
    }
}


using System;
using System.Collections.Generic;
using BankAccountManagementSystem.Services;


namespace BankAccountManagementSystem.Services
{
    public interface IRepository<T> where T : class
    {
        void Add(T item);

        IEnumerable<T> GetAll();

        T? Find(Func<T, bool> predicate);
    }
}

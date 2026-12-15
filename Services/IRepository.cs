
using System;
using System.Collections.Generic;

namespace BankAccountManagementSystem.Services
{
    public interface IRepository<T> where T : class
    {
        void Add(T item);

        void Update(T item);

        IEnumerable<T> GetAll();

        T? Find(Func<T, bool> predicate);
    }
}

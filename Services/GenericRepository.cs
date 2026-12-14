
using System;
using System.Collections.Generic;
using System.Linq;

namespace BankAccountManagementSystem.Services
{
    public class GenericRepository<T> : IRepository<T>
        where T : class
    {
        private readonly List<T> items = new List<T>();

        public void Add(T item)
        {
            if (item == null)
            {
                throw new ArgumentNullException(nameof(item));
            }

            items.Add(item);
        }

        public IEnumerable<T> GetAll()
        {
            return items.ToList();
        }

        public T? Find(Func<T, bool> predicate)
        {
            if (predicate == null)
            {
                throw new ArgumentNullException(nameof(predicate));
            }

            return items.FirstOrDefault(predicate);
        }
    }
}

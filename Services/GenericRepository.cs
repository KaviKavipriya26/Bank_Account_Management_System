
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace BankAccountManagementSystem.Services
{
    public class GenericRepository<T> : IRepository<T>
        where T : class
    {
        private readonly List<T> items;
        private readonly string filePath;

        private readonly JsonSerializerOptions options =
            new JsonSerializerOptions
            {
                WriteIndented = true
            };

        public GenericRepository(string filePath)
        {
            this.filePath = filePath;

            string? directory =
                Path.GetDirectoryName(filePath);

            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            items = LoadFromFile();
        }

        public void Add(T item)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item));

            items.Add(item);
            SaveToFile();
        }

        public void Update(T item)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item));

            int index = items.IndexOf(item);

            if (index == -1)
            {
                throw new InvalidOperationException(
                    "Account not found in repository."
                );
            }

            items[index] = item;
            SaveToFile();
        }

        public IEnumerable<T> GetAll()
        {
            return items.ToList();
        }

        public T? Find(Func<T, bool> predicate)
        {
            if (predicate == null)
                throw new ArgumentNullException(nameof(predicate));

            return items.FirstOrDefault(predicate);
        }

        public void SaveToFile()
        {
            string json =
                JsonSerializer.Serialize(items, options);

            File.WriteAllText(filePath, json);
        }

        private List<T> LoadFromFile()
        {
            if (!File.Exists(filePath))
                return new List<T>();

            string json = File.ReadAllText(filePath);

            if (string.IsNullOrWhiteSpace(json))
                return new List<T>();

            return JsonSerializer.Deserialize<List<T>>(
                json, options
            ) ?? new List<T>();
        }
    }
}

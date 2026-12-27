
using System;
using System.Collections.Generic;

namespace Day4Assignment
{
    public class GenericRepository<T>
        where T : class, new()
    {
        private List<T> items = new List<T>();

        public void Add(T item)
        {
            items.Add(item);
        }

        public List<T> GetAll()
        {
            return items;
        }

        public T CreateDefault()
        {
            return new T();
        }
    }

    public class Utility
    {
        public static void Swap<T>(ref T a, ref T b)
            where T : struct
        {
            T temp = a;
            a = b;
            b = temp;
        }
    }
}

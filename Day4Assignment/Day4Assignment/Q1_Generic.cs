
using System;

namespace Day4Assignment
{
    public class Q1_Generic
    {
        static void Main(string[] args)
        {
            GenericRepository<Product> repo =
                new GenericRepository<Product>();

            repo.Add(new Product(1, "Laptop"));
            repo.Add(new Product(2, "Mobile"));

            Console.WriteLine("Q1 - Generic Repository");

            foreach (Product p in repo.GetAll())
            {
                Console.WriteLine(p.Id + " " + p.Name);
            }

            int a = 10;
            int b = 20;

            Utility.Swap(ref a, ref b);

            Console.WriteLine("After Swap:");
            Console.WriteLine("A = " + a);
            Console.WriteLine("B = " + b);

            Console.ReadLine();
        }
    }
}

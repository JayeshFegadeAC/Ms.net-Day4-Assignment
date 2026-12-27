
using System;
using System.Collections;
using System.Collections.Generic;

namespace Day4Assignment
{
    public class Q2_Collections
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Q2 Collections Showcase");

            // ArrayList
            ArrayList arr = new ArrayList();

            arr.Add(10);
            arr.Add("Hello");
            arr.Add(20.5);

            Console.WriteLine("\nArrayList:");

            for (int i = 0; i < arr.Count; i++)
            {
                Console.WriteLine(arr[i]);
            }

            // Generic List
            List<string> courses = new List<string>();

            courses.Add("C#");
            courses.Add("Java");
            courses.Add("Python");

            courses.Insert(1, "SQL");
            courses.Remove("Java");

            Console.WriteLine("\nCourse List:");

            foreach (string c in courses)
            {
                Console.WriteLine(c);
            }

            // Enumerator
            List<string>.Enumerator e =
                courses.GetEnumerator();

            Console.WriteLine("\nEnumerator:");

            while (e.MoveNext())
            {
                Console.WriteLine(e.Current);
            }

            // Hashtable
            Hashtable employees = new Hashtable();

            employees.Add(101, "Rahul");
            employees.Add(102, "Amit");

            Console.WriteLine("\nHashtable:");

            foreach (DictionaryEntry item in employees)
            {
                Console.WriteLine(item.Key + " " + item.Value);
            }

            // Dictionary
            Dictionary<int, string> data =
                new Dictionary<int, string>();

            data.Add(101, "Rahul");
            data.Add(102, "Amit");

            Console.WriteLine("\nDictionary:");

            foreach (KeyValuePair<int, string> item in data)
            {
                Console.WriteLine(item.Key + " " + item.Value);
            }

            Console.ReadLine();
        }
    }
}

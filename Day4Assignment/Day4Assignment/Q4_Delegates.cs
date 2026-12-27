
using System;
using System.Collections.Generic;

namespace Day4Assignment
{
    public delegate void Notify();
    public delegate int MathOp(int a, int b);

    public class Q4_Delegates
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Q4 - Notification Calculator");

            // Multicast Delegate
            Notify notification = SendEmail;
            notification += SendSMS;

            notification();

            // Anonymous Method
            MathOp multiply = delegate (int a, int b)
            {
                return a * b;
            };

            Console.WriteLine(
                "Multiplication: " + multiply(5, 4));

            // Lambda
            MathOp add = (a, b) => a + b;

            Console.WriteLine(
                "Addition: " + add(10, 20));

            // Action
            Action<string> welcome =
                message => Console.WriteLine(message);

            welcome("Welcome to C# Assignment");

            // Func
            Func<int, int, int> calculate =
                (a, b) => a + b;

            Console.WriteLine(
                "Func Addition: " + calculate(10, 20));

            // Predicate
            List<int> numbers =
                new List<int>() { 10, 15, 20, 25, 30 };

            Predicate<int> isEven =
                n => n % 2 == 0;

            List<int> evenNumbers =
                numbers.FindAll(isEven);

            Console.WriteLine("\nEven Numbers:");

            foreach (int n in evenNumbers)
            {
                Console.WriteLine(n);
            }

            Console.ReadLine();
        }

        static void SendEmail()
        {
            Console.WriteLine("Email Sent Successfully");
        }

        static void SendSMS()
        {
            Console.WriteLine("SMS Sent Successfully");
        }
    }
}

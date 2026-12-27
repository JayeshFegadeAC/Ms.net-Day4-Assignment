
using System;
using System.Collections.Generic;
using System.Linq;

namespace Day4Assignment
{
    public class Q3_Tuple
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Q3 - Tuple Result Analyzer");

            List<int> marks = new List<int>()
            {
                70, 80, 60, 90, 50
            };

            var result = AnalyzeMarks(marks);

            Console.WriteLine("Minimum: " + result.Min);
            Console.WriteLine("Maximum: " + result.Max);
            Console.WriteLine("Average: " + result.Average);
            Console.WriteLine("Pass: " + result.Pass);

            // Classic Tuple
            Tuple<int, string, bool> student =
                Tuple.Create(101, "Rahul", true);

            Console.WriteLine("\nClassic Tuple:");
            Console.WriteLine(student.Item1);
            Console.WriteLine(student.Item2);
            Console.WriteLine(student.Item3);

            // Modern Named Tuple
            var student2 =
                (Id: 102, Name: "Amit", Active: true);

            Console.WriteLine("\nNamed Tuple:");
            Console.WriteLine(student2.Id);
            Console.WriteLine(student2.Name);
            Console.WriteLine(student2.Active);

            // Student Summary
            DisplayStudentSummary((103, "Priya", 85));

            Console.ReadLine();
        }

        static (int Min, int Max, double Average, bool Pass)
            AnalyzeMarks(List<int> marks)
        {
            int min = marks.Min();
            int max = marks.Max();
            double avg = marks.Average();

            bool pass = avg >= 40;

            return (min, max, avg, pass);
        }

        static void DisplayStudentSummary(
            (int Id, string Name, int Score) student)
        {
            Console.WriteLine("\nStudent Summary");
            Console.WriteLine("ID: " + student.Id);
            Console.WriteLine("Name: " + student.Name);
            Console.WriteLine("Score: " + student.Score);
        }
    }
}

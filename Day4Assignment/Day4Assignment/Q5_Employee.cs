
using System;

namespace Day4Assignment
{
    public class Q5_Employee
    {
        static void Main(string[] args)
        {
            EmployeeAdmin admin = new EmployeeAdmin();

            while (true)
            {
                Console.WriteLine("\nEMPLOYEE MANAGEMENT");
                Console.WriteLine("1. Add Employee");
                Console.WriteLine("2. View Employees");
                Console.WriteLine("3. Search Department");
                Console.WriteLine("4. Salary Statistics");
                Console.WriteLine("5. Delete Employee");
                Console.WriteLine("6. Exit");

                Console.Write("Enter Choice: ");

                int choice =
                    Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        {
                            Employee emp = new Employee();

                            Console.Write("Enter ID: ");
                            emp.Id = Convert.ToInt32(Console.ReadLine());

                            Console.Write("Enter Name: ");
                            emp.Name = Console.ReadLine() ?? "";

                            Console.Write("Enter Department: ");
                            emp.Department = Console.ReadLine() ?? "";

                            Console.Write("Enter Salary: ");
                            emp.Salary = Convert.ToDouble(Console.ReadLine());

                            admin.AddEmployee(emp);
                            break;
                        }

                    case 2:
                        foreach (Employee e in admin.GetAllEmployees())
                        {
                            Console.WriteLine(e);
                        }
                        break;

                    case 3:
                        {
                            Console.Write("Enter Department: ");
                            string dept = Console.ReadLine() ?? "";

                            var result = admin.FindEmployees(
                                e => e.Department.Equals(
                                    dept,
                                    StringComparison.OrdinalIgnoreCase));

                            foreach (Employee e in result)
                            {
                                Console.WriteLine(e);
                            }
                            break;
                        }

                    case 4:
                        {
                            var stats = admin.GetSalaryStats();

                            Console.WriteLine("Total Employees: " + stats.Count);
                            Console.WriteLine("Total Salary: " + stats.TotalSalary);
                            Console.WriteLine("Average Salary: " + stats.AverageSalary);
                            break;
                        }

                    case 5:
                        {
                            Console.Write("Enter Employee ID: ");
                            int id = Convert.ToInt32(Console.ReadLine());

                            admin.RemoveEmployee(id);
                            break;
                        }

                    case 6:
                        return;

                    default:
                        Console.WriteLine("Invalid Choice!");
                        break;
                }
            }
        }
    }
}

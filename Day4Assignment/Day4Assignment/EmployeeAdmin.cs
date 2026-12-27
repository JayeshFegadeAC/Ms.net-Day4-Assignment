
using System;
using System.Collections.Generic;
using System.Linq;

namespace Day4Assignment
{
    public class EmployeeAdmin
    {
        private List<Employee> employees =
            new List<Employee>();

        public Action<string> Notification;

        public EmployeeAdmin()
        {
            Notification = message =>
                Console.WriteLine("Console Log: " + message);

            Notification += message =>
                Console.WriteLine("Audit Log: " + message);
        }

        public void AddEmployee(Employee employee)
        {
            if (employees.Any(e => e.Id == employee.Id))
            {
                Console.WriteLine("Employee ID already exists!");
                return;
            }

            employees.Add(employee);

            Notification?.Invoke(
                employee.Name + " added successfully");
        }

        public List<Employee> GetAllEmployees()
        {
            return employees;
        }

        public void RemoveEmployee(int id)
        {
            Employee emp =
                employees.FirstOrDefault(e => e.Id == id);

            if (emp != null)
            {
                employees.Remove(emp);

                Notification?.Invoke(
                    emp.Name + " removed successfully");
            }
            else
            {
                Console.WriteLine("Employee not found!");
            }
        }

        public List<Employee> FindEmployees(
            Predicate<Employee> condition)
        {
            return employees.FindAll(condition);
        }

        public (int Count, double TotalSalary, double AverageSalary)
            GetSalaryStats()
        {
            int count = employees.Count;
            double total = employees.Sum(e => e.Salary);
            double average = count > 0 ? total / count : 0;

            return (count, total, average);
        }
    }
}

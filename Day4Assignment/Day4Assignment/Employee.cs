
namespace Day4Assignment
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Department { get; set; }
        public double Salary { get; set; }

        public Employee()
        {
            Name = "";
            Department = "";
        }

        public override string ToString()
        {
            return $"ID: {Id}, Name: {Name}, " +
                   $"Department: {Department}, Salary: {Salary}";
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace HW3_Operator_Overloading
{
    internal class Employee(int id, string firstName, string lastName, decimal salary)
    {
        public int Id { get; set; } = id;
        public string FirstName { get; set; } = firstName;
        public string LastName { get; set; } = lastName;
        public decimal Salary { get; set; } = salary;

        public static Employee operator +(Employee employee, decimal increase)
        {
            if (increase < 0) throw new ArgumentException("Отрицательное значение");
            return new Employee(employee.Id, employee.FirstName, employee.LastName, employee.Salary + increase);
        }
        public static Employee operator -(Employee employee, decimal decrease)
        {
            if (decrease < 0) throw new ArgumentException("Отрицательное значение");
            return new Employee(employee.Id, employee.FirstName, employee.LastName, employee.Salary - decrease);
        }
        public static bool operator ==(Employee employee1, Employee employee2)
        {
            if (employee1.Salary == employee2.Salary)
                return true;
            else
                return false;
        }
        public static bool operator !=(Employee employee1, Employee employee2)
        {
            if (employee1.Salary != employee2.Salary)
                return true;
            else
                return false;
        }
        public static bool operator >(Employee employee1, Employee employee2)
        {
            if (employee1.Salary > employee2.Salary)
                return true;
            else
                return false;
        }
        public static bool operator <(Employee employee1, Employee employee2)
        {
            if (employee1.Salary < employee2.Salary)
                return true;
            else
                return false;
        }
        public override bool Equals(object? obj)
        {
            if (obj is not Employee secondEmployee)
                return false;

            return Salary == secondEmployee.Salary;
        }
        public override int GetHashCode()
        {
            return HashCode.Combine(Salary);
        }
        public static void ShowWork(Employee firstEmployee, Employee secondEmployee = null)
        {
            #region salarychanges
            Console.WriteLine($"{new string('-', 20)} checking salary changes {new string('-', 20)}");
            Console.WriteLine($"Old {firstEmployee.FirstName} salary: {firstEmployee.Salary}");
            Console.WriteLine("Add salary by 5345");
            var addSalary = firstEmployee + 5345;
            Console.WriteLine($"New {firstEmployee.FirstName} salary: {addSalary.Salary}");
            Console.WriteLine("Subtract salary by 6895");
            var subSalary = addSalary - 6895;
            Console.WriteLine($"New {firstEmployee.FirstName} salary: {subSalary.Salary}\n");
            #endregion

            #region comparison operators
            Console.WriteLine($"{new string('-', 20)} checking comparison operators {new string('-', 20)}");
            Console.WriteLine($"Is {secondEmployee.FirstName} salary == {firstEmployee.FirstName} salary: {secondEmployee == firstEmployee}");
            Console.WriteLine($"{firstEmployee.FirstName} salary != {secondEmployee.FirstName} salary: {firstEmployee != secondEmployee}\n");
            Console.WriteLine($"Is {secondEmployee.FirstName} salary > than {firstEmployee.FirstName}: {secondEmployee > firstEmployee}");
            Console.WriteLine($"Is {firstEmployee.FirstName} salary > than {secondEmployee.FirstName}: {firstEmployee > secondEmployee}");
            #endregion
        }
    }
}

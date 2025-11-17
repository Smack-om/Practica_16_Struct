using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_16_5
{
    public enum EmploymentStatus { Active, OnLeave, Terminated }
    internal class Program
    {
        static void Main(string[] args)
        {
            var emp = new Employee("Пётр", new DateTime(2020, 3, 15), EmploymentStatus.Active);
            Console.WriteLine(emp.GetYearsWorked());
            emp.HireDate = null;
            Console.WriteLine(emp.GetYearsWorked());
            Console.WriteLine(emp);

        }
    }
}

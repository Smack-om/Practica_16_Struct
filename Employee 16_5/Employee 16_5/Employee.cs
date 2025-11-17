using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_16_5
{
    internal class Employee
    {
        public string Name;
        public DateTime? HireDate;
        public EmploymentStatus Status;

        public Employee(string name, DateTime? hireDate, EmploymentStatus status)
        {
            Name = name;
            HireDate = hireDate;
            Status = status;
        }

        public int GetYearsWorked()
        {
            if (!HireDate.HasValue) return -1;
            TimeSpan timeSinceHired = DateTime.Now - HireDate.Value;
            return (int)(timeSinceHired.Days / 365);
        }
        public override string ToString()
        {
            if (GetYearsWorked() == -1) return $"{Name}, статус: {Status}, cтаж: не указан.";
            return $"{Name}, статус: {Status}, стаж: {GetYearsWorked()}";
        }
    }
}

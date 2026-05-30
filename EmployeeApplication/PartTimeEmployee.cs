
using System;
using EmployeeApplication;

namespace EmployeeApplication
{
    public class PartTimeEmployee : IEmployee
    {
        // Properties
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Department { get; set; }
        public string JobTitle { get; set; }

        public double RatePerHour { get; set; }
        public double HoursWorked { get; set; }

        // Method to compute salary
        public double ComputeSalary()
        {
            return RatePerHour * HoursWorked;
        }
    }
}

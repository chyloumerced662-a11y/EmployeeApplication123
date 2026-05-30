
using System;

namespace EmployeeApplication
{
    public interface IEmployee
    {
        // Properties
        string FirstName { get; set; }
        string LastName { get; set; }
        string Department { get; set; }
        string JobTitle { get; set; }

        double RatePerHour { get; set; }
        double HoursWorked { get; set; }

        // Method
        double ComputeSalary();
    }
}

// Import Console for reading/writing standard output.
using System;

// Match the namespace used in Employee.cs.
namespace OperatorsAssignment
{
    // Entry-point class for the console application.
    internal class Program
    {
        // Main method executed when the console app starts.
        private static void Main()
        {
            // Instantiate the first Employee object and assign values to its properties.
            Employee employee1 = new Employee
            {
                Id = 101,
                FirstName = "Aarav",
                LastName = "Sharma"
            };

            // Instantiate the second Employee object with the same Id but different name properties.
            Employee employee2 = new Employee
            {
                Id = 101,
                FirstName = "Priya",
                LastName = "Patel"
            };

            // Compare both Employee objects using the overloaded "==" operator.
            bool areEqual = employee1 == employee2;

            // Compare both Employee objects using the overloaded "!=" operator.
            bool areNotEqual = employee1 != employee2;

            // Display the result of the "==" comparison.
            Console.WriteLine($"employee1 == employee2: {areEqual}");

            // Display the result of the "!=" comparison.
            Console.WriteLine($"employee1 != employee2: {areNotEqual}");
        }
    }
}

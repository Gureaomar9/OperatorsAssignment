// Namespace grouping the classes for this console application.
namespace OperatorsAssignment
{
    // Defines the Employee class representing a staff member.
    public class Employee
    {
        // Unique identifier for the employee, used to determine equality.
        public int Id { get; set; }

        // Employee's given name.
        public string FirstName { get; set; } = string.Empty;

        // Employee's family name.
        public string LastName { get; set; } = string.Empty;

        // Overloads the "==" operator to compare two Employee instances by their Id.
        public static bool operator ==(Employee? left, Employee? right)
        {
            // If both references point to the exact same object (or both are null), they are equal.
            if (ReferenceEquals(left, right))
            {
                return true;
            }

            // If only one side is null, they cannot be equal.
            if (left is null || right is null)
            {
                return false;
            }

            // Compare the Id properties for equality.
            return left.Id == right.Id;
        }

        // Overloads the "!=" operator as the required counterpart to "==".
        public static bool operator !=(Employee? left, Employee? right)
        {
            // Delegate to the overloaded "==" operator and negate the result.
            return !(left == right);
        }

        // Overrides Object.Equals so equality checks stay consistent with "==" and "!=".
        public override bool Equals(object? obj)
        {
            // Return false if the compared object is not an Employee.
            if (obj is not Employee other)
            {
                return false;
            }

            // Reuse the overloaded "==" operator.
            return this == other;
        }

        // Overrides Object.GetHashCode whenever Equals is overridden, keyed on Id.
        public override int GetHashCode()
        {
            // Generate a hash code from the Id property.
            return Id.GetHashCode();
        }
    }
}

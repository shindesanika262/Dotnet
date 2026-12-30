
using System;

namespace EmployeeApp
{
    // Abstract Class
    abstract class Employee
    {
        // Abstract Method
        public abstract void Work();

        // Normal Method
        public void Display()
        {
            Console.WriteLine("Employee Details");
        }
    }

    // Child Class
    class Developer : Employee
    {
        public override void Work()
        {
            Console.WriteLine("Developer is writing code");
        }
    }
}

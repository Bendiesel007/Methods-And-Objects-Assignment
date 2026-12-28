using MethodsAndObjects;
using System;

namespace MethodsAndObjects
{   
    public class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // Create an Employee instance
                Employee employee = new Employee
                {
                    FirstName = "Sean",
                    LastName = "Jones",
                    Id = 12345
                };

                // Display employee details
                employee.SayName();
                Console.WriteLine($"Employee ID: {employee.Id}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }

            // Wait for user input before closing
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}


//Name: John Doe
//Employee ID: 12345

//Press any key to exit...

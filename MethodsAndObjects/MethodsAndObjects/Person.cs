using System;
using System.Collections.Generic;
using System.Text;

namespace MethodsAndObjects
{
    public class Person
    {
        // Properties for first and last name
        public string FirstName { get; set; }
        public string LastName { get; set; }

        // Method to display full name
        public void SayName()
        {
            // Handle null or empty values gracefully
            string fullName = $"{FirstName ?? "[Unknown]"} {LastName ?? "[Unknown]"}";
            Console.WriteLine($"Name: {fullName}");
        }
    }

}
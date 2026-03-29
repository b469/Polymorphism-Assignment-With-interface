using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphism_Assignment_With_interface
{
  public class Program
    {
        static void Main(string[] args)

        {
             Quit quit = new Quit(); // Create an instance of the Quit class
            Student Luis = new Student() { FirstName = "Luis", LastName = "Bolivar", Id = 12345 }; // Create an instance of the Student class and set properties
            Luis.Quit(); // Call the Quit method on the Student instance to display the quit message
            const string message = "Press any key to exit."; // Define a constant message to prompt the user to exit
            Console.WriteLine(message);
            Console.ReadKey();


        }
    }

    public class Student
    {
        public string FirstName { get; set; }// Property to store the student's first name
        public string LastName { get; set; }
        public int Id { get; set; }

        public void Quit()
        {
            Console.WriteLine($"{FirstName} {LastName} (Id: {Id}) has quit."); // Display a quit message with the student's information
        }
    }

    public class Quit // This class can be used to handle quitting actions, but it currently does not implement the IQuittable interface
    {
        // add members as needed
    }
}

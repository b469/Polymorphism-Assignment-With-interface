using System;

namespace Polymorphism_Assignment_With_interface
{
    public class QuitHandler : IQuittable // Implement the IQuittable interface
    {
        public void Quit() // Implement the Quit method without parameters
        {
            Console.WriteLine("You have quit the program."); // Default quit message
        }

        public void Quit(string message) // Implement the Quit method with a custom message
        {
            Console.WriteLine(message); // Display the custom quit message
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphism_Assignment_With_interface
{
    internal interface IQuittable // Define the IQuittable interface
    {
        void Quit(); // Method to quit without a message
        void Quit(string message);// Method to quit with a custom message
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Welcome_to_Package_Express
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //Instructions:
            Console.WriteLine("Welcome to Package Express. Please follow the instructions below."); //Welcome message
            Console.WriteLine("Please enter the package weight:"); //Prompt for weight
            int weight = Convert.ToInt32(Console.ReadLine());  //Convert weight to integer
            Console.WriteLine("Please enter the package height:");  //Prompt for height
            int height = Convert.ToInt32(Console.ReadLine());  //Convert height to integer  
            Console.WriteLine("Please enter the package length:"); //Prompt for length
            int length = Convert.ToInt32(Console.ReadLine());  //Convert length to integer
            string result = (weight > 50 || height > 50 || length > 50) ? "Package too big to be shipped via Package Express. Have a good day." : 
                 "Your estimated total for shipping this package is: $" + ((weight * height * length) / 100).ToString() + "\nThank you!"; //Ternary operator to determine if
                                                                                                                                          //package is too big or calculate shipping cost
            Console.WriteLine("Thank you for your input. " + result); //Output result to user
            char wait = Console.ReadKey().KeyChar;  //Wait for user input before closing console
            Console.WriteLine("Goodbye!"); //Farewell message
            Console.ReadKey(); //Wait for user input before closing console
            
             








        }
    }
}

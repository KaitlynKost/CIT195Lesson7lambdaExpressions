using System;
using System.Security.Cryptography.X509Certificates;
namespace lambdaExpressions
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Allow user to enter 2 double value numbers
            double valueX;
            string userInput = "";
            while(!double.TryParse(userInput, out valueX))
            {
                Console.WriteLine("Enter value x: ");
                userInput = Console.ReadLine();
            }
            double valueY;
            userInput = "";
            while (!double.TryParse(userInput, out valueY))
            {
                Console.WriteLine("Enter value y: ");
                userInput = Console.ReadLine();
            }
            //Lambda expression to add the numbers
            var addNumbers = (double x, double y) => x + y;
            //Lambda expression to multiply the numbers
            var multiplyNumbers = (double x, double y) => x * y;
            //Lambda statement to compare the 2 numbers and return the smaller value
            var smallerValue = (double x, double y) => { if (x > y) { return y; } else { return x; } };

            //Console.WriteLine statement with all lambda expressions
            Console.WriteLine($"x + y = {addNumbers(valueX, valueY)}\nx * y = {multiplyNumbers(valueX, valueY)}\nSmaller value of x and y: {smallerValue(valueX, valueY)}");
        }
    }
}

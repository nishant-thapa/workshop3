using System;

namespace Workshop3
{
    public class Operators
    {
        // Method to add two numbers and print the sum
        public void Add(int a, int b)
        {
            int sum = a + b;
            Console.WriteLine($"Sum of {a} and {b} = {sum}");
        }

        // Method to subtract two numbers and print the difference
        public void Subtract(int a, int b)
        {
            int difference = a - b;
            Console.WriteLine($"Difference of {a} and {b} = {difference}");
        }

        // Method to multiply two numbers and print the product
        public void Multiply(int a, int b)
        {
            int product = a * b;
            Console.WriteLine($"Product of {a} and {b} = {product}");
        }

        // Method to divide two numbers and print the result
        public void Divide(int a, int b)
        {
            if (b != 0)
            {
                double result = (double)a / b;
                Console.WriteLine($"Division of {a} by {b} = {result}");
            }
            else
            {
                Console.WriteLine("Error: Division by zero is not allowed!");
            }
        }

        // Method to determine if a number is odd or even using ternary operator
        public void OddEvenFinder(int number)
        {
            string result = (number % 2 == 0) ? "Even Number" : "Odd Number";
            Console.WriteLine($"{number} is an {result}");
        }
    }
}
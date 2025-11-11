using System;

namespace Workshop3
{
    public class LoopDemonstration
    {
        // Method to calculate sum from 1 to N using for loop
        public void CalculateSumWithForLoop()
        {
            Console.WriteLine("=== Sum Calculator (For Loop) ===");
            
            try
            {
                Console.Write("Enter a number N to calculate sum from 1 to N: ");
                string? input = Console.ReadLine();
                
                if (int.TryParse(input, out int n))
                {
                    if (n <= 0)
                    {
                        Console.WriteLine("Please enter a positive number.");
                        return;
                    }
                    
                    int sum = 0;
                    
                    // Using for loop to calculate sum from 1 to N
                    for (int i = 1; i <= n; i++)
                    {
                        sum += i;
                    }
                    
                    Console.WriteLine($"Sum from 1 to {n} = {sum}");
                    
                    // Show the calculation breakdown for small numbers
                    if (n <= 10)
                    {
                        Console.Write("Calculation: ");
                        for (int i = 1; i <= n; i++)
                        {
                            Console.Write(i);
                            if (i < n) Console.Write(" + ");
                        }
                        Console.WriteLine($" = {sum}");
                    }
                }
                else
                {
                    Console.WriteLine("Invalid input! Please enter a valid number.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }
            
            Console.WriteLine();
        }
        
        // Method to print numbers 1 to 20 using while loop with continue and break
        public void PrintNumbersWithWhileLoop()
        {
            Console.WriteLine("=== Numbers 1-20 (While Loop with Skip & Stop) ===");
            Console.WriteLine("Rules: Skip multiples of 4, Stop at 15");
            
            int number = 1;
            
            // Using while loop to print numbers from 1 to 20
            while (number <= 20)
            {
                // Stop (break) when number is 15
                if (number == 15)
                {
                    Console.WriteLine($"Stopping at {number} (break condition)");
                    break;
                }
                
                // Skip (continue) multiples of 4
                if (number % 4 == 0)
                {
                    Console.WriteLine($"Skipping {number} (multiple of 4)");
                    number++;
                    continue;
                }
                
                // Print the number
                Console.WriteLine($"Number: {number}");
                number++;
            }
            
            Console.WriteLine();
        }
        
        // Method to find sum of array elements using foreach loop
        public void CalculateArraySumWithForeachLoop()
        {
            Console.WriteLine("=== Array Sum Calculator (Foreach Loop) ===");
            
            // Create a sample array with some numbers
            int[] numbers = { 10, 25, 33, 42, 15, 8, 77, 91, 6, 50 };
            
            Console.WriteLine("Array elements: " + string.Join(", ", numbers));
            
            int sum = 0;
            
            // Using foreach loop to calculate sum of all elements
            foreach (int number in numbers)
            {
                sum += number;
            }
            
            Console.WriteLine($"Sum of all array elements: {sum}");
            Console.WriteLine($"Number of elements: {numbers.Length}");
            Console.WriteLine($"Average: {(double)sum / numbers.Length:F2}");
            
            // Show detailed calculation
            Console.Write("Calculation: ");
            for (int i = 0; i < numbers.Length; i++)
            {
                Console.Write(numbers[i]);
                if (i < numbers.Length - 1) Console.Write(" + ");
            }
            Console.WriteLine($" = {sum}");
            
            Console.WriteLine();
        }
        
        // Method to demonstrate user input for array (bonus feature)
        public void CalculateUserArraySum()
        {
            Console.WriteLine("=== Custom Array Sum (User Input) ===");
            
            try
            {
                Console.Write("Enter numbers separated by commas (e.g., 1,2,3,4,5): ");
                string? input = Console.ReadLine();
                
                if (!string.IsNullOrWhiteSpace(input))
                {
                    string[] stringNumbers = input.Split(',');
                    int[] userNumbers = new int[stringNumbers.Length];
                    bool validInput = true;
                    
                    // Parse user input into integer array
                    for (int i = 0; i < stringNumbers.Length; i++)
                    {
                        if (!int.TryParse(stringNumbers[i].Trim(), out userNumbers[i]))
                        {
                            Console.WriteLine($"Invalid number: '{stringNumbers[i].Trim()}'");
                            validInput = false;
                            break;
                        }
                    }
                    
                    if (validInput)
                    {
                        Console.WriteLine("Your array: " + string.Join(", ", userNumbers));
                        
                        int sum = 0;
                        
                        // Using foreach loop to calculate sum
                        foreach (int number in userNumbers)
                        {
                            sum += number;
                        }
                        
                        Console.WriteLine($"Sum of your array elements: {sum}");
                    }
                }
                else
                {
                    Console.WriteLine("No input provided.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }
            
            Console.WriteLine();
        }
    }
}
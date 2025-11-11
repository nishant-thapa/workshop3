using System;

namespace Workshop3
{
    public class AgeRangeChecker
    {
        public void CheckAgeRange()
        {
            Console.WriteLine("=== Age Range Checker ===");
            
            try
            {
                // Ask user for age input
                Console.Write("Please enter your age: ");
                string? input = Console.ReadLine();
                
                // Validate input and convert to integer
                if (int.TryParse(input, out int age))
                {
                    // Check for negative age
                    if (age < 0)
                    {
                        Console.WriteLine("Invalid input! Age cannot be negative.");
                        return;
                    }
                    
                    // Determine age range using if-else-if statements
                    string ageCategory;
                    
                    if (age < 13)
                    {
                        ageCategory = "Child";
                    }
                    else if (age >= 13 && age <= 19)
                    {
                        ageCategory = "Teenager";
                    }
                    else // age >= 20
                    {
                        ageCategory = "Adult";
                    }
                    
                    // Display the result
                    Console.WriteLine($"Age: {age}");
                    Console.WriteLine($"Age Range: {ageCategory}");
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
        
        // Alternative method that demonstrates multiple test cases
        public void DemoAgeRanges()
        {
            Console.WriteLine("=== Age Range Demo (Test Cases) ===");
            
            int[] testAges = { 5, 10, 13, 16, 19, 20, 25, 65 };
            
            foreach (int age in testAges)
            {
                string ageCategory;
                
                if (age < 13)
                {
                    ageCategory = "Child";
                }
                else if (age >= 13 && age <= 19)
                {
                    ageCategory = "Teenager";
                }
                else // age >= 20
                {
                    ageCategory = "Adult";
                }
                
                Console.WriteLine($"Age {age}: {ageCategory}");
            }
            
            Console.WriteLine();
        }
    }
}
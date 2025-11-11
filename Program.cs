using System;

namespace Workshop3
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== C# Operators  ===\n");
            
            // Create an instance of the Operators class
            Operators calculator = new Operators();
            
            // Call all the methods of the Operators class
            
            // Testing Add method
            calculator.Add(15, 25);
            calculator.Add(100, 50);
            
            Console.WriteLine(); // Empty line for better formatting
            
            // Testing Subtract method
            calculator.Subtract(50, 20);
            calculator.Subtract(100, 75);
            
            Console.WriteLine(); // Empty line for better formatting
            
            // Testing Multiply method
            calculator.Multiply(8, 7);
            calculator.Multiply(12, 5);
            
            Console.WriteLine(); // Empty line for better formatting
            
            // Testing Divide method
            calculator.Divide(100, 4);
            calculator.Divide(15, 3);
            calculator.Divide(10, 0); // Test division by zero
            
            Console.WriteLine(); // Empty line for better formatting
            
            // Testing OddEvenFinder method
            calculator.OddEvenFinder(15);
            calculator.OddEvenFinder(20);
            calculator.OddEvenFinder(7);
            calculator.OddEvenFinder(100);
            calculator.OddEvenFinder(1);
            
            Console.WriteLine(); // Empty line for better formatting
            
            // Testing NullOperations class
            NullOperations nullOps = new NullOperations();
            nullOps.PerformNullChecks();
            
            // Testing AgeRangeChecker class
            AgeRangeChecker ageChecker = new AgeRangeChecker();
            
            // First show demo with test cases
            ageChecker.DemoAgeRanges();
            
            // Then ask user for input
            ageChecker.CheckAgeRange();
            
            // Testing DayOfWeekChecker class
            DayOfWeekChecker dayChecker = new DayOfWeekChecker();
            
            // First show demo with all days
            dayChecker.DemoDaysOfWeek();
            
            // Then ask user for input
            dayChecker.CheckDayOfWeek();
            
            // Testing LoopDemonstration class
            LoopDemonstration loopDemo = new LoopDemonstration();
            
            // Demonstrate for loop with sum calculation
            loopDemo.CalculateSumWithForLoop();
            
            // Demonstrate while loop with continue and break
            loopDemo.PrintNumbersWithWhileLoop();
            
            // Demonstrate foreach loop with array sum
            loopDemo.CalculateArraySumWithForeachLoop();
            
            // Bonus: User input array sum
            loopDemo.CalculateUserArraySum();
            
            // Testing ExceptionHandling class
            ExceptionHandling exceptionDemo = new ExceptionHandling();
            
            // Program 1: Number conversion with try-catch-finally
            exceptionDemo.NumberConversionWithExceptionHandling();
            
            // Program 2: Password validation with throw
            exceptionDemo.PasswordValidationWithThrow();
            
            // Bonus demos
            exceptionDemo.DemoExceptionScenarios();
            exceptionDemo.CustomExceptionDemo();
            
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
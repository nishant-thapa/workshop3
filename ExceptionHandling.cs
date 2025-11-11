using System;

namespace Workshop3
{
    public class ExceptionHandling
    {
        // Program 1: Number conversion with exception handling
        public void NumberConversionWithExceptionHandling()
        {
            Console.WriteLine("=== Number Conversion with Exception Handling ===");
            
            try
            {
                Console.Write("Enter a number to convert to integer: ");
                string? input = Console.ReadLine();
                
                // This will throw an exception if input is invalid
                int number = Convert.ToInt32(input);
                
                Console.WriteLine($"Successfully converted: {number}");
                Console.WriteLine($"Number type: {number.GetType().Name}");
            }
            catch (FormatException)
            {
                // Catch invalid format (letters, special characters, etc.)
                Console.WriteLine("Invalid number format");
            }
            catch (OverflowException)
            {
                // Catch numbers too large for int32
                Console.WriteLine("Number is too large or too small for integer");
            }
            catch (ArgumentNullException)
            {
                // Catch null input
                Console.WriteLine("No input provided");
            }
            finally
            {
                // This block always executes
                Console.WriteLine("Program Executed");
            }
            
            Console.WriteLine();
        }
        
        // Program 2: Password validation with custom exception throwing
        public void PasswordValidationWithThrow()
        {
            Console.WriteLine("=== Password Validation with Exception Throwing ===");
            
            try
            {
                Console.Write("Enter a password: ");
                string? password = Console.ReadLine();
                
                // Check if password is null or empty
                if (string.IsNullOrEmpty(password))
                {
                    throw new ArgumentException("Password cannot be empty");
                }
                
                // Check password length and throw exception if less than 6 characters
                if (password.Length < 6)
                {
                    throw new ArgumentException("Password must be at least 6 characters.");
                }
                
                // If we reach here, password is valid
                Console.WriteLine("Password satisfied the requirement");
                Console.WriteLine($"Password length: {password.Length} characters");
            }
            catch (ArgumentException ex)
            {
                // Catch custom thrown exceptions
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                // Catch any other unexpected exceptions
                Console.WriteLine($"An unexpected error occurred: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("Password validation completed");
            }
            
            Console.WriteLine();
        }
        
        // Bonus: Combined demo with multiple test cases
        public void DemoExceptionScenarios()
        {
            Console.WriteLine("=== Exception Handling Demo (Various Scenarios) ===");
            
            // Demo different input scenarios for number conversion
            string[] testInputs = { "123", "abc", "999999999999999999999", "", "12.5" };
            
            foreach (string testInput in testInputs)
            {
                Console.WriteLine($"Testing input: '{testInput}'");
                
                try
                {
                    int result = Convert.ToInt32(testInput);
                    Console.WriteLine($"  Result: {result}");
                }
                catch (FormatException)
                {
                    Console.WriteLine("  Invalid number format");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("  Number overflow");
                }
                catch (ArgumentNullException)
                {
                    Console.WriteLine("  Null input");
                }
                finally
                {
                    Console.WriteLine("  Test completed");
                }
                
                Console.WriteLine();
            }
            
            // Demo password validation scenarios
            string[] testPasswords = { "12345", "password123", "abc", "secure_password", "" };
            
            Console.WriteLine("Password validation tests:");
            foreach (string testPassword in testPasswords)
            {
                Console.WriteLine($"Testing password: '{testPassword}'");
                
                try
                {
                    if (string.IsNullOrEmpty(testPassword))
                    {
                        throw new ArgumentException("Password cannot be empty");
                    }
                    
                    if (testPassword.Length < 6)
                    {
                        throw new ArgumentException("Password must be at least 6 characters.");
                    }
                    
                    Console.WriteLine("  Password satisfied the requirement");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"  {ex.Message}");
                }
                finally
                {
                    Console.WriteLine("  Password test completed");
                }
                
                Console.WriteLine();
            }
        }
        
        // Advanced: Custom exception class demonstration
        public void CustomExceptionDemo()
        {
            Console.WriteLine("=== Custom Exception Demo ===");
            
            try
            {
                Console.Write("Enter your age for validation: ");
                string? input = Console.ReadLine();
                
                if (!int.TryParse(input, out int age))
                {
                    throw new InvalidAgeException("Age must be a valid number");
                }
                
                if (age < 0)
                {
                    throw new InvalidAgeException("Age cannot be negative");
                }
                
                if (age > 150)
                {
                    throw new InvalidAgeException("Age seems unrealistic (over 150)");
                }
                
                Console.WriteLine($"Valid age entered: {age}");
            }
            catch (InvalidAgeException ex)
            {
                Console.WriteLine($"Age Validation Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("Age validation process completed");
            }
            
            Console.WriteLine();
        }
    }
    
    // Custom exception class
    public class InvalidAgeException : Exception
    {
        public InvalidAgeException(string message) : base(message)
        {
        }
        
        public InvalidAgeException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
using System;

namespace Workshop3
{
    public class NullOperations
    {
        public void PerformNullChecks()
        {
            Console.WriteLine("=== Null Operations Demo ===");
            
            // Declare a string variable and assign null to it
            string? username = null;
            
            Console.WriteLine("1. Initial value of username: " + (username ?? "null"));
            
            // Use Ternary Operator to check if username is null
            Console.WriteLine("\n2. Using Ternary Operator (? :):");
            string ternaryResult = username != null ? username : "Username is not available";
            Console.WriteLine(ternaryResult);
            
            // Use Null-Coalescing Operator (??) for null checking
            Console.WriteLine("\n3. Using Null-Coalescing Operator (??):");
            string nullCoalescingResult = username ?? "Username is not available";
            Console.WriteLine(nullCoalescingResult);
            
            // Use Null-Coalescing Assignment Operator (??=) to assign value only if null
            Console.WriteLine("\n4. Using Null-Coalescing Assignment Operator (??=):");
            Console.WriteLine("Before assignment: " + (username ?? "null"));
            
            username ??= "DefaultUser";
            
            Console.WriteLine("After assignment: " + username);
            
            // Test the assignment operator with a non-null value
            Console.WriteLine("\n5. Testing ??= with non-null value:");
            username ??= "AnotherUser"; // This should NOT change the value
            Console.WriteLine("Value remains: " + username);
            
            Console.WriteLine();
        }
    }
}
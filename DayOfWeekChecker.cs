using System;

namespace Workshop3
{
    public class DayOfWeekChecker
    {
        public void CheckDayOfWeek()
        {
            Console.WriteLine("=== Day of the Week Checker ===");
            
            try
            {
                // Ask user for day number input
                Console.Write("Please enter a number (1-7) to get the day of the week: ");
                string? input = Console.ReadLine();
                
                // Validate input and convert to integer
                if (int.TryParse(input, out int dayNumber))
                {
                    // Use switch statement to determine day of the week
                    switch (dayNumber)
                    {
                        case 1:
                            Console.WriteLine("Sunday");
                            break;
                        case 2:
                            Console.WriteLine("Monday");
                            break;
                        case 3:
                            Console.WriteLine("Tuesday");
                            break;
                        case 4:
                            Console.WriteLine("Wednesday");
                            break;
                        case 5:
                            Console.WriteLine("Thursday");
                            break;
                        case 6:
                            Console.WriteLine("Friday");
                            break;
                        case 7:
                            Console.WriteLine("Saturday");
                            break;
                        default:
                            Console.WriteLine("Invalid day number");
                            break;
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
        
        // Alternative method that demonstrates all cases
        public void DemoDaysOfWeek()
        {
            Console.WriteLine("=== Days of the Week Demo ===");
            
            Console.WriteLine("Day Number -> Day Name:");
            
            for (int i = 1; i <= 8; i++) // Include 8 to show invalid case
            {
                string dayName = i switch
                {
                    1 => "Sunday",
                    2 => "Monday",
                    3 => "Tuesday",
                    4 => "Wednesday",
                    5 => "Thursday",
                    6 => "Friday",
                    7 => "Saturday",
                    _ => "Invalid day number"
                };
                
                Console.WriteLine($"{i} -> {dayName}");
            }
            
            Console.WriteLine();
        }
    }
}
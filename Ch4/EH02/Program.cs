using System;

class Program
{
    static void Main()
    {
        try
        {
            string input = Console.ReadLine();
            int number = int.Parse(input);
            int result = 100 / number;
            Console.WriteLine($"Result: {result}");
        }
        catch (FormatException ex)
        {
            // Specific handling for invalid number format
            Console.WriteLine($"Invalid number format: {ex.Message}");
        }
        catch (DivideByZeroException ex)
        {
            // Specific handling for division by zero
            Console.WriteLine($"Cannot divide by zero: {ex.Message}");
        }
        catch (Exception ex)
        {
            // Fallback for unexpected errors, placed last
            Console.WriteLine($"Unexpected error: {ex.Message}");
        }
    }
}
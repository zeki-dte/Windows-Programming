using System;

class Program
{
    static void Main()
    {
        try
        {
            int numerator = 20;
            int denominator = 0;

            // Throws DivideByZeroException because denominator is 0
            int result = numerator / denominator;
            Console.WriteLine($"Result: {result}");
        }
        catch (DivideByZeroException ex)
        {
            Console.WriteLine($"Error: Cannot divide by zero. ({ex.Message})");
        }

        Console.WriteLine("Program continues safely.");
    }
}
using System;

class Program
{
    static void Main()
    {
        try
        {
            string input = "abc";

            // Throws FormatException because "abc" cannot be parsed as an integer
            int age = int.Parse(input);
            Console.WriteLine($"Age: {age}");
        }
        catch (FormatException ex)
        {
            Console.WriteLine($"Error: Invalid number format. ({ex.Message})");
        }

        Console.WriteLine("Program continues safely.");
    }
}
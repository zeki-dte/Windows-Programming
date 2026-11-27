using System;

class Program
{
    static void Main()
    {
        try
        {
            string[] days = { "Monday", "Tuesday", "Wednesday" };

            // Valid indexes are 0, 1, and 2; index 5 throws IndexOutOfRangeException
            Console.WriteLine(days[5]);
        }
        catch (IndexOutOfRangeException ex)
        {
            Console.WriteLine($"Error: Array index is out of range. ({ex.Message})");
        }

        Console.WriteLine("Program continues safely.");
    }
}
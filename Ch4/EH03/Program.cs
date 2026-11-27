using System;

class Program
{
    static void Main()
    {
        try
        {
            string text = "abc";
            int value = int.Parse(text); // Throws FormatException
        }
        catch (FormatException ex)
        {
            // More specific exception comes first
            Console.WriteLine($"Format error: {ex.Message}");
        }
        catch (Exception ex)
        {
            // General exception comes last
            Console.WriteLine($"General error: {ex.Message}");
        }

        // Execution resumes here if no exception is rethrown
        Console.WriteLine("Continuing program execution...");
    }
}
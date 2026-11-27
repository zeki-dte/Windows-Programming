using System;

class Program
{
    static void Main()
    {
        try
        {
            string message = null;

            // Throws NullReferenceException because message points to null
            int length = message.Length;
            Console.WriteLine($"Length: {length}");
        }
        catch (NullReferenceException ex)
        {
            Console.WriteLine($"Error: Object reference is null. ({ex.Message})");
        }

        Console.WriteLine("Program continues safely.");
    }
}
using System;

class Program
{
    static void Main()
    {
        try
        {
            MethodA();
        }
        catch (Exception ex)
        {
            // Catches the exception propagated up from MethodB
            Console.WriteLine($"Caught in Main: {ex.Message}");
        }
    }

    static void MethodA()
    {
        MethodB();
    }

    static void MethodB()
    {
        // Explicitly throws an exception
        throw new InvalidOperationException("An unexpected situation occurred.");
    }
}
using System;

class Program
{
    static void Main()
    {
        try
        {
            int largeNumber = 500;

            // Byte only supports 0 to 255, so converting 500 throws OverflowException
            byte smallValue = Convert.ToByte(largeNumber);
            Console.WriteLine($"Converted byte: {smallValue}");
        }
        catch (OverflowException ex)
        {
            Console.WriteLine($"Error: Value is outside the byte range (0-255). ({ex.Message})");
        }

        Console.WriteLine("Program continues safely.");
    }
}
using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            int num1, num2;
            byte result;

            num1 = 30;
            num2 = 60;
            result = Convert.ToByte(num1 * num2);
            Console.WriteLine("{0} x {1} = {2}", num1, num2, result);
        }
        catch (OverflowException ex)
        {
            // Catches conversion or arithmetic overflow outside byte range (0-255)
            Console.WriteLine($"Value overflowed byte range: {ex.Message}");
        }
        catch (Exception ex)
        {
            // Catches any other unexpected exception
            Console.WriteLine($"Unexpected error: {ex.Message}");
        }

        Console.ReadLine();
    }
}
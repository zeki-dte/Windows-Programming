using System;

class Program
{
    static void Main()
    {
        try
        {
            int x = 10;
            int y = 0;
            int result = x / y; 
        }
        catch (DivideByZeroException ex)
        {
            Console.WriteLine("No divi by zero!");
            Console.WriteLine(ex.StackTrace); 
        }
    }
}
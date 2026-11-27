using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string[] list = new string[5];
            list[0] = "Sunday";
            list[1] = "Monday";
            list[2] = "Tuesday";
            list[3] = "Wednesday";
            list[4] = "Thursday";

            for (int i = 0; i <= 5; i++)
            {
                Console.WriteLine(list[i].ToString());
            }
        }
        catch (IndexOutOfRangeException ex)
        {
            // Catches the out-of-bounds array access
            Console.WriteLine($"Index out of range: {ex.Message}");
        }
        catch (Exception ex)
        {
            // Catches any other unexpected exception
            Console.WriteLine($"Unexpected error: {ex.Message}");
        }

        Console.ReadLine();
    }
}
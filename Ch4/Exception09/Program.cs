using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string filePath = "missing_notes.txt";

            // Throws FileNotFoundException if the file does not exist
            string content = File.ReadAllText(filePath);
            Console.WriteLine(content);
        }
        catch (FileNotFoundException ex)
        {
            Console.WriteLine($"Error: File was not found. ({ex.Message})");
        }
        finally
        {
            // Runs whether an exception occurred or not
            Console.WriteLine("Finally block: Cleanup or closing step completed.");
        }

        Console.WriteLine("Program continues safely.");
    }
}
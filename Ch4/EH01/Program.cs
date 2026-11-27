using System;
using System.IO;

class Program
{
    static void Main()
    {
        StreamReader reader = null;

        try
        {
            reader = new StreamReader("data.txt");
            Console.WriteLine(reader.ReadToEnd());
        }
        finally
        {
            // Runs whether an exception occurs or not
            if (reader != null)
            {
                reader.Close();
            }
            Console.WriteLine("Cleanup completed.");
        }
    }
}
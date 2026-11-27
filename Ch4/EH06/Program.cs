using System;

class Program
{
    static void Main()
    {
        try
        {
            Console.Write("Enter miles driven: ");
            double milesDriven = double.Parse(Console.ReadLine());

            Console.Write("Enter gallons used: ");
            double gallonsUsed = double.Parse(Console.ReadLine());

            if (gallonsUsed == 0)
            {
                Console.WriteLine("Gallons used cannot be zero.");
                return;
            }

            double mpg = milesDriven / gallonsUsed;
            Console.WriteLine($"Miles per gallon (MPG): {mpg:F2}");
        }
        catch (FormatException ex)
        {
            // Catches invalid numeric format when converting string input to double
            Console.WriteLine($"Invalid input! Please enter valid numbers. ({ex.Message})");
        }
        catch (Exception ex)
        {
            // Catches any other unexpected errors
            Console.WriteLine($"An unexpected error occurred: {ex.Message}");
        }
    }
}
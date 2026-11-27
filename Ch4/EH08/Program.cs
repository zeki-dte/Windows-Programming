using System;

// Custom exception class for invalid numbers or out-of-range values
class InvalidNumberException : Exception
{
    public InvalidNumberException() : base("Invalid number or out of range.") { }

    public InvalidNumberException(string message) : base(message) { }
}

class Program
{
    // Reads an integer from console within [start...end] inclusive
    static int ReadNumber(int start, int end)
    {
        Console.Write($"Enter an integer in [{start}...{end}]: ");
        string input = Console.ReadLine();

        if (!int.TryParse(input, out int number))
        {
            throw new InvalidNumberException($"'{input}' is not a valid integer.");
        }

        if (number < start || number > end)
        {
            throw new InvalidNumberException($"Number {number} is outside the allowed range [{start}...{end}].");
        }

        return number;
    }

    static void Main()
    {
        const int count = 10;
        int[] numbers = new int[count];
        int minAllowed = 2; // Strictly greater than 1

        try
        {
            for (int i = 0; i < count; i++)
            {
                // Keep upper bound below 100 while leaving room for remaining numbers
                int maxAllowed = 99 - (count - 1 - i);
                numbers[i] = ReadNumber(minAllowed, maxAllowed);
                minAllowed = numbers[i] + 1; // Enforce strictly increasing order
            }

            Console.WriteLine("\nValid sequence entered:");
            Console.WriteLine(string.Join(" < ", numbers));
        }
        catch (InvalidNumberException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected error: {ex.Message}");
        }
    }
}
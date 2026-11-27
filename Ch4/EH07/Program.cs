using System;

// Custom (user-defined) exception class
class InvalidNumberException : Exception
{
    public InvalidNumberException() : base("Invalid Number") { }

    public InvalidNumberException(string message) : base(message) { }
}

class Program
{
    static void Main()
    {
        try
        {
            Console.Write("Enter a positive integer: ");
            string input = Console.ReadLine();

            if (!int.TryParse(input, out int number) || number <= 0)
            {
                throw new InvalidNumberException("Invalid Number");
            }

            double sqrt = Math.Sqrt(number);
            Console.WriteLine($"Square root of {number} is: {sqrt}");
        }
        catch (InvalidNumberException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch (Exception)
        {
            Console.WriteLine("Invalid Number");
        }
        finally
        {
            // Executes in all cases before program finishes
            Console.WriteLine("Good Bye");
        }
    }
}
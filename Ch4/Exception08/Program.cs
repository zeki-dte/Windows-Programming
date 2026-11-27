using System;

class Program
{
    static void Main()
    {
        try
        {
            // 150 is outside the allowed 0..100 range
            SetDiscountPercentage(150);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine($"Error: Argument is out of range. ({ex.Message})");
        }

        Console.WriteLine("Program continues safely.");
    }

    static void SetDiscountPercentage(int discount)
    {
        if (discount < 0 || discount > 100)
        {
            throw new ArgumentOutOfRangeException(
                nameof(discount),
                "Discount percentage must be between 0 and 100."
            );
        }

        Console.WriteLine($"Discount set to {discount}%.");
    }
}
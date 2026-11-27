using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Simple Scientific Calculator ===");
        Console.WriteLine("1. Addition (+)");
        Console.WriteLine("2. Subtraction (-)");
        Console.WriteLine("3. Multiplication (*)");
        Console.WriteLine("4. Division (/)");
        Console.WriteLine("5. Power (x^y)");
        Console.WriteLine("6. Square Root (√x)");
        Console.WriteLine("7. Sin(x)");
        Console.WriteLine("8. Cos(x)");
        Console.WriteLine("9. Tan(x)");
        Console.WriteLine("10. Log(x)");

        Console.Write("\nChoose an operation (1-10): ");
        int choice = Convert.ToInt32(Console.ReadLine());

        double num1, num2, result = 0;

        // Operations that need TWO numbers (1 to 5)
        if (choice >= 1 && choice <= 5)
        {
            Console.Write("Enter first number: ");
            num1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter second number: ");
            num2 = Convert.ToDouble(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    result = num1 + num2;
                    break;
                case 2:
                    result = num1 - num2;
                    break;
                case 3:
                    result = num1 * num2;
                    break;
                case 4:
                    if (num2 != 0)
                        result = num1 / num2;
                    else
                        Console.WriteLine("Error: Cannot divide by zero!");
                    break;
                case 5:
                    result = Math.Pow(num1, num2);
                    break;
            }
            Console.WriteLine("Result: " + result);
        }
        // Operations that need ONE number (6 to 10)
        else if (choice >= 6 && choice <= 10)
        {
            Console.Write("Enter number: ");
            num1 = Convert.ToDouble(Console.ReadLine());

            switch (choice)
            {
                case 6:
                    result = Math.Sqrt(num1);
                    break;
                case 7:
                    // Math.Sin uses Radians, so we convert Degrees to Radians
                    result = Math.Sin(num1 * (Math.PI / 180));
                    break;
                case 8:
                    result = Math.Cos(num1 * (Math.PI / 180));
                    break;
                case 9:
                    result = Math.Tan(num1 * (Math.PI / 180));
                    break;
                case 10:
                    result = Math.Log10(num1);
                    break;
            }
            Console.WriteLine("Result: " + result);
        }
        else
        {
            Console.WriteLine("Invalid choice! Please select between 1 and 10.");
        }
    }
}
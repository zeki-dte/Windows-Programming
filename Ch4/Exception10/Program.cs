using System;

class InsufficientBalanceException : Exception
{
    public InsufficientBalanceException() : base("Insufficient balance for this transaction.") { }

    public InsufficientBalanceException(string message) : base(message) { }
}

class Program
{
    static void Main()
    {
        try
        {
            decimal currentBalance = 250m;
            decimal withdrawAmount = 600m;

            Withdraw(currentBalance, withdrawAmount);
        }
        catch (InsufficientBalanceException ex)
        {
            Console.WriteLine($"Transaction failed: {ex.Message}");
        }

        Console.WriteLine("Program continues safely.");
    }

    static void Withdraw(decimal balance, decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Withdrawal amount must be greater than zero.");
        }

        if (amount > balance)
        {
            throw new InsufficientBalanceException(
                $"Cannot withdraw {amount}. Available balance is {balance}."
            );
        }

        decimal remainingBalance = balance - amount;
        Console.WriteLine($"Withdrawal successful. Remaining balance: {remainingBalance}");
    }
}
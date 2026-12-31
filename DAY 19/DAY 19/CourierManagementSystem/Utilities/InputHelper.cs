using CourierManagement.Exceptions;

namespace CourierManagement.Utilities;

public static class InputHelper
{
    public static string ReadRequired(string message)
    {
        while (true)
        {
            Console.Write(message);

            string? value = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(value))
                return value.Trim();

            Console.WriteLine("Input cannot be empty. Try again.");
        }
    }

    public static double ReadWeight()
    {
        while (true)
        {
            try
            {
                Console.Write("Enter package weight (kg): ");

                double weight = double.Parse(Console.ReadLine() ?? "");

                if (weight <= 0 || weight > 50)
                {
                    throw new InvalidWeightException(
                        "Package weight must be greater than 0 and not exceed 50 kg.");
                }

                return weight;
            }
            catch (FormatException)
            {
                Console.WriteLine("Please enter a numeric weight.");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Weight is too large.");
            }
            catch (InvalidWeightException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }

    public static int ReadInt(
        string message,
        int min = 0,
        int max = int.MaxValue)
    {
        while (true)
        {
            try
            {
                Console.Write(message);

                int value = int.Parse(Console.ReadLine() ?? "");

                if (value < min || value > max)
                    throw new ArgumentException(
                        $"Enter a number between {min} and {max}.");

                return value;
            }
            catch (FormatException)
            {
                Console.WriteLine("Enter a valid integer.");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Number is outside the supported range.");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }

    public static double ReadPositiveDouble(string message)
    {
        while (true)
        {
            try
            {
                Console.Write(message);

                double value = double.Parse(Console.ReadLine() ?? "");

                if (value <= 0 || double.IsInfinity(value) || double.IsNaN(value))
                    throw new ArgumentException("Enter a positive number.");

                return value;
            }
            catch (FormatException)
            {
                Console.WriteLine("Enter a valid number.");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Number is too large.");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }

    public static decimal ReadDecimal(string message)
    {
        while (true)
        {
            try
            {
                Console.Write(message);

                decimal value = decimal.Parse(Console.ReadLine() ?? "");

                if (value < 0)
                    throw new ArgumentException("Amount cannot be negative.");

                return value;
            }
            catch (FormatException)
            {
                Console.WriteLine("Enter a valid amount.");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Amount is too large.");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
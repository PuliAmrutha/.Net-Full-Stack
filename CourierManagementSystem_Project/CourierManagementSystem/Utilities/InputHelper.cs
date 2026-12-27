namespace CourierManagement.Utilities;

public static class InputHelper
{
    public static string ReadRequiredString(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? value = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(value))
                return value.Trim();

            Console.WriteLine("This value is required. Please try again.");
        }
    }

    public static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            try { return int.Parse(Console.ReadLine() ?? ""); }
            catch (FormatException) { Console.WriteLine("Please enter a whole number."); }
            catch (OverflowException) { Console.WriteLine("That number is outside the allowed range."); }
        }
    }

    public static double ReadDouble(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            try { return double.Parse(Console.ReadLine() ?? "", System.Globalization.CultureInfo.InvariantCulture); }
            catch (FormatException) { Console.WriteLine("Please enter a valid number."); }
            catch (OverflowException) { Console.WriteLine("That number is too large."); }
        }
    }

    public static decimal ReadDecimal(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            try { return decimal.Parse(Console.ReadLine() ?? "", System.Globalization.CultureInfo.InvariantCulture); }
            catch (FormatException) { Console.WriteLine("Please enter a valid amount."); }
            catch (OverflowException) { Console.WriteLine("That amount is too large."); }
        }
    }
}

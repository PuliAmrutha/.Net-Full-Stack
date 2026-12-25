using System;

class Program
{
    static void Main()
    {
        decimal price = 1000;
        int days = 9;
        OutParameters p1 = new OutParameters();
        p1.CalculateRentalBill(price, days, out decimal baseRentAmt, out decimal gstamt, out decimal finalamt);
        Console.Write("Rental Price Per Day:" + "Rs" + price);
        Console.Write("Rental Days:" + days);
        Console.Write("Base Rental Amount:" + "RS" + baseRentAmt);
        Console.Write("GST Amount :" + "Rs" + gstamt);
        Console.Write("Final Rental Amount : " + "Rs" + finalamt);

    }
}

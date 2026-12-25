using System;

class Program1
{
    static void Main()
    {
        decimal rentprice = 2000;
        InParameters p2 = new InParameters();
        p2.DisplayRentalPrice(in rentprice);
        Console.WriteLine("Original Rental Price: " + rentprice);
    }
}

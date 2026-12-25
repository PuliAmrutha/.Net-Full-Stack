using System;

class Program5
{
    static void Main()
    {
        RentalService r1 = new RentalService();

        // 1. CalculateBill() - Non-static overloading

        Console.WriteLine("----- Calculate Bill -----");

        decimal bill1 = r1.CalculateBill(2000m);
        Console.WriteLine("Bill 1: Rs. " + bill1);

        decimal bill2 = r1.CalculateBill(2000m, 3);
        Console.WriteLine("Bill 2: Rs. " + bill2);

        decimal bill3 = r1.CalculateBill(2000m, 3, 10m);
        Console.WriteLine("Bill 3: Rs. " + bill3);

        // 2. SearchVehicle() - Static overloading

        Console.WriteLine("\n----- Search Vehicle -----");

        RentalService.SearchVehicle(101);

        RentalService.SearchVehicle("BMW");

        RentalService.SearchVehicle(3000m);

        // 3. DisplayBooking() - Non-static overloading

        Console.WriteLine("\n----- Display Booking -----");

        r1.DisplayBooking(501, "Amrutha");

        Console.WriteLine();

        r1.DisplayBooking("Ravi", 502);
    }
}

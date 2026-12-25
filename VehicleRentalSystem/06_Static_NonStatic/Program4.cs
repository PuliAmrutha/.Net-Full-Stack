using System;

class Program4
{
    static void Main()
    {
        // STATIC METHODS

        Console.WriteLine("----- Company Details -----");

        StaticAndNonStatic.DisplayCompanyDetails();

        Console.WriteLine("\n----- GST Calculation -----");

        decimal gst = StaticAndNonStatic.CalculateGST(5000);
        Console.WriteLine("GST Amount: Rs. " + gst);

        Console.WriteLine("\n----- Rental Days Validation -----");

        bool valid = StaticAndNonStatic.ValidateRentalDays(5);
        Console.WriteLine("Valid Rental Days: " + valid);

        // CREATE OBJECTS

        StaticAndNonStatic v1 = new StaticAndNonStatic()
        {
            VehicleId = 101,
            VehicleName = "BMW",
            RentalPricePerDay = 2000,
            IsAvailable = true
        };

        StaticAndNonStatic v2 = new StaticAndNonStatic()
        {
            VehicleId = 102,
            VehicleName = "Royal Enfield",
            RentalPricePerDay = 1000,
            IsAvailable = true
        };

        // NON-STATIC METHODS

        Console.WriteLine("\n----- Vehicle Details -----");

        v1.DisplayVehicleDetails();

        Console.WriteLine("\n----- Rent Vehicle -----");

        v1.RentVehicle();

        Console.WriteLine("\n----- Calculate Rental -----");

        decimal amount = v1.CalculateRental(3);
        Console.WriteLine("Rental Amount: Rs. " + amount);

        Console.WriteLine("\n----- Update Rental Price -----");

        v2.UpdateRentalPrice(1500);

        Console.WriteLine("\n----- Return Vehicle -----");

        v1.ReturnVehicle();

        // DISPLAY STATISTICS

        Console.WriteLine("\n----- Final Statistics -----");

        StaticAndNonStatic.DisplayStatistics();
    }
}

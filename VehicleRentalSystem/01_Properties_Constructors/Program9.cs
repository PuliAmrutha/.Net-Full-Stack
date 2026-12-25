using System;

class Program9
{
    static void Main()
    {
        // 1. Parameterless Constructor
        Vehicle v1 = new Vehicle();

        Console.WriteLine("---- Parameterless Constructor ----");
        Console.WriteLine("Vehicle Name: " + v1.VehicleName);
        Console.WriteLine("Vehicle Color: " + v1.VehicleColor);
        Console.WriteLine("Availability: " + v1.IsAvailable);


        // 2. Parameterized Constructor
        Vehicle v2 = new Vehicle(101, "BMW", 2000)
        {
            RegistrationNumber = 123456789,
            VehicleColor = "Black",
            RentalDays = 3
        };

        Console.WriteLine("\n---- Parameterized Constructor ----");
        Console.WriteLine("Vehicle ID: " + v2.VehicleId);
        Console.WriteLine("Vehicle Name: " + v2.VehicleName);
        Console.WriteLine("Rental Price: " + v2.RentalPricePerDay);
        Console.WriteLine("Registration Number: " + v2.RegistrationNumber);


        // 3. Copy Constructor
        Vehicle v3 = new Vehicle(v2, 102);

        Console.WriteLine("\n---- Copy Constructor ----");
        Console.WriteLine("Vehicle ID: " + v3.VehicleId);
        Console.WriteLine("Vehicle Name: " + v3.VehicleName);
        Console.WriteLine("Vehicle Color: " + v3.VehicleColor);
        Console.WriteLine("Rental Price: " + v3.RentalPricePerDay);


        // 4. Write-Only Property
        v2.CustomerPin = "1234";


        // 5. Auto-Implemented Properties
        v2.CustomerName = "Amrutha";
        v2.CustomerEmail = "amrutha@gmail.com";
        v2.PhoneNumber = "9876543210";

        Console.WriteLine("\n---- Customer Details ----");
        Console.WriteLine("Customer Name: " + v2.CustomerName);
        Console.WriteLine("Email: " + v2.CustomerEmail);
        Console.WriteLine("Phone: " + v2.PhoneNumber);


        // 6. Computed Properties
        Console.WriteLine("\n---- Rental Bill ----");
        Console.WriteLine("Base Amount: " + v2.TotalRentalAmount);
        Console.WriteLine("GST Amount: " + v2.GSTAmount);
        Console.WriteLine("Grand Total: " + v2.GrandTotal);


        // 7. Static Members
        Console.WriteLine("\n---- Static Details ----");
        Console.WriteLine("Company Name: " + Vehicle.companyName);
        Console.WriteLine("Total Vehicles: " + Vehicle.totalVehicles);
        Console.WriteLine("Total Bookings: " + Vehicle.totalBookings);


        // 8. Readonly Variable
        Console.WriteLine("Registration Date: " + v2.registrationDate);


        // 9. Private Constructor using Static Factory Method
        RentalConfiguration config =
            RentalConfiguration.CreateConfiguration();

        Console.WriteLine("\n---- Rental Configuration ----");
        Console.WriteLine("Company Name: " + config.CompanyName);
        Console.WriteLine("GST Rate: " + config.GSTRate + "%");
    }
}

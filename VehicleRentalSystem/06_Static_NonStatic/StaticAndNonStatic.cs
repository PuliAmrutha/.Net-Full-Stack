using System;

class StaticAndNonStatic
{
    // Instance Properties
    public int VehicleId { get; set; }
    public string VehicleName { get; set; } = "";
    public decimal RentalPricePerDay { get; set; }
    public bool IsAvailable { get; set; } = true;

    // Static Properties
    public static string CompanyName { get; set; }
    public static int TotalVehicles { get; set; }
    public static int TotalBookings { get; set; }
    public static decimal TotalRevenue { get; set; }

    // Static Constructor
    static StaticAndNonStatic()
    {
        CompanyName = "Amrutha Vehicle Rentals";
        TotalVehicles = 0;
        TotalBookings = 0;
        TotalRevenue = 0;
    }

    // 1. Static Method
    public static void DisplayCompanyDetails()
    {
        Console.WriteLine("Company Name: " + CompanyName);
        Console.WriteLine("GST Rate: 18%");
    }

    // 2. Static Method
    public static void DisplayStatistics()
    {
        Console.WriteLine("Total Vehicles: " + TotalVehicles);
        Console.WriteLine("Total Bookings: " + TotalBookings);
        Console.WriteLine("Total Revenue: Rs. " + TotalRevenue);
    }

    // 3. Static Method
    public static decimal CalculateGST(decimal amount)
    {
        return amount * 18 / 100;
    }

    // 4. Static Method
    public static bool ValidateRentalDays(int days)
    {
        return days >= 1 && days <= 30;
    }

    // Constructor
    public StaticAndNonStatic()
    {
        TotalVehicles++;
    }

    // 5. Non-Static Method
    public void DisplayVehicleDetails()
    {
        Console.WriteLine("Vehicle ID: " + VehicleId);
        Console.WriteLine("Vehicle Name: " + VehicleName);
        Console.WriteLine("Rental Price Per Day: Rs. " + RentalPricePerDay);
        Console.WriteLine("Available: " + IsAvailable);
    }

    // 6. Non-Static Method
    public void RentVehicle()
    {
        if (IsAvailable)
        {
            IsAvailable = false;
            TotalBookings++;

            Console.WriteLine(VehicleName + " rented successfully!");
        }
        else
        {
            Console.WriteLine("Vehicle is already rented.");
        }
    }

    // 7. Non-Static Method
    public void ReturnVehicle()
    {
        if (!IsAvailable)
        {
            IsAvailable = true;
            Console.WriteLine(VehicleName + " returned successfully!");
        }
        else
        {
            Console.WriteLine("Vehicle is already available.");
        }
    }

    // 8. Non-Static Method
    public decimal CalculateRental(int days)
    {
        if (ValidateRentalDays(days))
        {
            decimal amount = RentalPricePerDay * days;
            return amount;
        }

        Console.WriteLine("Invalid Rental Days!");
        return 0;
    }

    // 9. Non-Static Method
    public void UpdateRentalPrice(decimal price)
    {
        if (price > 0)
        {
            RentalPricePerDay = price;
            Console.WriteLine("Rental Price Updated Successfully!");
        }
        else
        {
            Console.WriteLine("Invalid Rental Price!");
        }
    }
}

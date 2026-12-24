
using System;
using System.Linq;
class Vehicle
{
    // Read-Only Property
    private int vehicleId;

    public int VehicleId
    {
        get
        {
            return vehicleId;
        }
    }

    // Init-Only Property
    public long RegistrationNumber { get; init; }

    // Read-Write Property
    private int rentalPricePerDay;

    public int RentalPricePerDay
    {
        get
        {
            return rentalPricePerDay;
        }
        set
        {
            if (value > 0)
            {
                rentalPricePerDay = value;
            }
            else
            {
                Console.WriteLine("Invalid Rental Price!");
            }
        }
    }

    // Auto-Implemented Properties
    public string VehicleName { get; set; } = "";
    public string VehicleColor { get; set; } = "";
    public string CustomerName { get; set; } = "";
    public string CustomerEmail { get; set; } = "";
    public string PhoneNumber { get; set; } = "";

    // Write-Only Property
    private string customerPin = "";

    public string CustomerPin
    {
        set
        {
            if (value != null &&
                value.Length == 4 &&
                value.All(char.IsDigit))
            {
                customerPin = value;
                Console.WriteLine("PIN assigned successfully!");
            }
            else
            {
                Console.WriteLine("Invalid PIN!");
            }
        }
    }

    // Availability
    public bool IsAvailable { get; set; }

    // Static Variables
    public static string companyName = "Amrutha Rentals";
    public static int totalVehicles;
    public static int totalBookings;
    public static int totalRevenue;

    // Constants
    public const int GST_RATE = 18;
    public const int MAX_RENTAL_DAYS = 30;

    // Rental Days
    public int RentalDays { get; set; }

    // Computed Properties
    public decimal TotalRentalAmount =>
        (decimal)RentalPricePerDay * RentalDays;

    public decimal GSTAmount =>
        TotalRentalAmount * GST_RATE / 100;

    public decimal GrandTotal =>
        TotalRentalAmount + GSTAmount;

    // Readonly Variable
    public readonly DateOnly registrationDate =
        DateOnly.FromDateTime(DateTime.Now);

    // Parameterless Constructor
    public Vehicle()
    {
        VehicleName = "Scooty";
        VehicleColor = "Red";
        IsAvailable = true;
    }

    // Parameterized Constructor
    public Vehicle(int vehicleId, string vehicleName, int rentalPricePerDay)
    {
        this.vehicleId = vehicleId;
        this.VehicleName = vehicleName;
        this.RentalPricePerDay = rentalPricePerDay;
    }
    public Vehicle(Vehicle obj, int newVehicleId)
    {
        this.vehicleId = newVehicleId;

        this.VehicleName = obj.VehicleName;
        this.VehicleColor = obj.VehicleColor;
        this.RentalPricePerDay = obj.RentalPricePerDay;

        this.IsAvailable = obj.IsAvailable;
    }
    static Vehicle()
    {
        companyName = "BS rental vehicles";
        totalVehicles = 0;
        totalBookings = 0;
        totalRevenue = 0;
        Console.WriteLine("vehicles are initialized");
    }

}

class RentalConfiguration
{
    public string CompanyName { get; set; }
    public int GSTRate { get; set; }

    // Private Constructor
    private RentalConfiguration()
    {
        CompanyName = "Amrutha Vehicle Rentals";
        GSTRate = 18;
    }

    // Static method to create and return an object
    public static RentalConfiguration CreateConfiguration()
    {
        return new RentalConfiguration();
    }
}
class Car : Vehicle
{
    public Car(int vehicleId, string vehicleName, int rentalPricePerDay) : base(vehicleId, vehicleName, rentalPricePerDay)
    {
        Console.WriteLine("car constructor called");
    }
}

class Bike : Vehicle
{
    public Bike(int vehicleId, string vehicleName, int rentalPricePerDay) : base(vehicleId, vehicleName, rentalPricePerDay)
    {
        Console.WriteLine("Bike constructor called");
    }
}

class Truck : Vehicle
{
    public Truck(int vehicleId, string vehicleName, int rentalPricePerDay) : base(vehicleId, vehicleName, rentalPricePerDay)
    {
        Console.WriteLine("Truck constructor called");
    }
}

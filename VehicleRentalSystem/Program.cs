class Vehicle
{
    // Instance variables
    private int vehicleId;
    public int VehicleId
    {
        get
        {
            return vehicleId;
        }
    }
    public Vehicle(int vehicleId)
    {
        this.vehicleId = vehicleId;
    }
    public string? vehicleName;
    private long registrationNumber;
    public long RegistrationNumber{get;init;}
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
                Console.WriteLine("InvalidRental Price! Price must be greater than zero.");
            }
        }
    }
    // Auto-Implemented Properties

    public string VehicleName { get; set; }

    public string VehicleColor { get; set; }

    public string CustomerName { get; set; }

    public string CustomerEmail { get; set; }

    public string PhoneNumber { get; set; }
    private string customerPin;

    public string CustomerPin
    {
        set
        {
            if (value.Length == 4 &&
                value.All(char.IsDigit))
            {
                customerPin = value;
                Console.WriteLine("Customer PIN assigned successfully!");
            }
            else
            {
                Console.WriteLine("Invalid PIN! PIN must contain exactly 4 digits.");
            }
        }
    }

    public string? isAvailable;

    // Static variables
    public static string? companyName;
    public static int totalVehicles;
    public static int totalBookings;
    public static int totalRevenue;

    // Constants
     public int RentalDays { get; set; }

    public const int GST_RATE = 18;

    // Computed Property
    public int TotalRentalAmount =>
        RentalPricePerDay * RentalDays;

    // Computed Property
    public decimal GSTAmount =>
        (decimal)TotalRentalAmount * GST_RATE / 100;
    public const int MAX_RENTAL_DAYS = 30;

    // Readonly variable
    public readonly DateOnly registrationDate = DateOnly.FromDateTime(DateTime.Now);
}

class Car : Vehicle
{
}

class Bike : Vehicle
{
}

class Truck : Vehicle
{
}
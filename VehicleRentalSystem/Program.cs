
using System;
using System.Linq;
using System.Security.Cryptography;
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
class OutParameters
{
    public void CalculateRentalBill(decimal RentalPricePerDay, int NumberofRentalDays, out decimal BaseRentalAmount, out decimal GSTAmount, out decimal FinalRentalAmount)
    {
        BaseRentalAmount = RentalPricePerDay * NumberofRentalDays;
        GSTAmount = BaseRentalAmount * 18 / 100;
        FinalRentalAmount = BaseRentalAmount + GSTAmount;
    }
}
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
class InParameters
{
    public void DisplayRentalPrice(in decimal rentalPrice)
    {
        Console.WriteLine("Rental Price: " + rentalPrice);
    }
}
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
class ParamsParameter
{
    public decimal CalculateTotalAdditionalCharges(params decimal[] charges)
    {
        decimal total = 0;

        foreach (decimal charge in charges)
        {
            total += charge;
        }

        return total;
    }
    static void Main()
    {
        ParamsParameter pp1 = new ParamsParameter();

        // Zero arguments
        decimal total1 = pp1.CalculateTotalAdditionalCharges();
        Console.WriteLine("Zero Charges: Rs. " + total1);

        // Two arguments
        decimal total2 = pp1.CalculateTotalAdditionalCharges(100, 500);
        Console.WriteLine("Two Charges: Rs. " + total2);

        // Three arguments
        decimal total3 = pp1.CalculateTotalAdditionalCharges(100, 500, 200);
        Console.WriteLine("Three Charges: Rs. " + total3);

        // Five arguments
        decimal total5 = pp1.CalculateTotalAdditionalCharges(100, 500, 200, 300, 400);
        Console.WriteLine("Five Charges: Rs. " + total5);
    }

}
class OptionalParamter
{
    public void BookVehicle(
        int vehicleId,
        string customerName,
        int rentalDays = 1,
        bool insuranceRequired = false,
        decimal discountPercentage = 0)
    {
        Console.WriteLine("----- Vehicle Booking Details -----");

        Console.WriteLine("Vehicle ID: " + vehicleId);
        Console.WriteLine("Customer Name: " + customerName);
        Console.WriteLine("Rental Days: " + rentalDays);
        Console.WriteLine("Insurance Required: " + insuranceRequired);
        Console.WriteLine("Discount Percentage: " + discountPercentage + "%");

        Console.WriteLine("-----------------------------------");
    }
}
class Program3
{
    static void Main()
    {
        OptionalParamter v1 = new OptionalParamter();

        // 1. Using only required parameters
        v1.BookVehicle(101, "Amrutha");

        Console.WriteLine();

        // 2. Providing all parameters
        v1.BookVehicle(102, "Ravi", 5, true, 10);

        Console.WriteLine();

        // 3. Using named arguments
        v1.BookVehicle(
            vehicleId: 103,
            customerName: "Priya",
            rentalDays: 7,
            insuranceRequired: true,
            discountPercentage: 15);

        Console.WriteLine();

        // 4. Skipping optional parameters using named arguments
        v1.BookVehicle(
            vehicleId: 104,
            customerName: "Krishna",
            insuranceRequired: true);
    }
}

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
class RentalService
{
    // =================================
    // 1. Variation in Number of Parameters
    // =================================

    // CalculateBill with one parameter
    public decimal CalculateBill(decimal price)
    {
        return price;
    }

    // CalculateBill with two parameters
    public decimal CalculateBill(decimal price, int days)
    {
        return price * days;
    }

    // CalculateBill with three parameters
    public decimal CalculateBill(decimal price, int days, decimal discount)
    {
        decimal total = price * days;

        decimal discountAmount = total * discount / 100;

        return total - discountAmount;
    }

    // =================================
    // 2. Variation in Data Types
    // =================================

    // Search using Vehicle ID
    public static void SearchVehicle(int vehicleId)
    {
        Console.WriteLine("Searching Vehicle ID: " + vehicleId);
    }

    // Search using Vehicle Name
    public static void SearchVehicle(string vehicleName)
    {
        Console.WriteLine("Searching Vehicle Name: " + vehicleName);
    }

    // Search using Maximum Rental Price
    public static void SearchVehicle(decimal maximumRentalPrice)
    {
        Console.WriteLine("Searching Vehicles Under Rs. " + maximumRentalPrice);
    }

    // =================================
    // 3. Variation in Order of Parameters
    // =================================

    // Booking with ID first
    public void DisplayBooking(int bookingId, string customerName)
    {
        Console.WriteLine("Booking ID: " + bookingId);
        Console.WriteLine("Customer Name: " + customerName);
    }

    // Booking with Name first
    public void DisplayBooking(string customerName, int bookingId)
    {
        Console.WriteLine("Customer Name: " + customerName);
        Console.WriteLine("Booking ID: " + bookingId);
    }
}

// =================================
// Main Class
// =================================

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
class Vehicle1
{
    public int VehicleId { get; set; }
    public string VehicleName { get; set; }
    public decimal RentalPricePerDay { get; set; }

    public Vehicle1(int vehicleId, string vehicleName, decimal rentalPricePerDay)
    {
        if (vehicleId <= 0)
            throw new ArgumentException("Vehicle ID must be greater than zero.");

        if (string.IsNullOrWhiteSpace(vehicleName))
            throw new ArgumentException("Vehicle name cannot be empty.");

        if (rentalPricePerDay <= 0)
            throw new ArgumentException("Rental price must be greater than zero.");

        VehicleId = vehicleId;
        VehicleName = vehicleName;
        RentalPricePerDay = rentalPricePerDay;
    }

    public virtual decimal CalculateRental(int days)
    {
        if (days < 1 || days > 30)
            throw new ArgumentException("Rental days must be between 1 and 30.");

        return RentalPricePerDay * days;
    }

    public virtual void DisplayVehicleDetails()
    {
        Console.WriteLine("Vehicle ID: " + VehicleId);
        Console.WriteLine("Vehicle Name: " + VehicleName);
        Console.WriteLine("Daily Rent: Rs. " + RentalPricePerDay);
    }
}

class Car : Vehicle1
{
    public Car(int id, string name, decimal price)
        : base(id, name, price) { }

    public override decimal CalculateRental(int days)
    {
        decimal baseAmount = base.CalculateRental(days);
        return baseAmount + 500;
    }

    public override void DisplayVehicleDetails()
    {
        base.DisplayVehicleDetails();
        Console.WriteLine("Insurance Charge: Rs. 500");
    }
}

class Bike : Vehicle1
{
    public Bike(int id, string name, decimal price)
        : base(id, name, price) { }

    public override decimal CalculateRental(int days)
    {
        decimal baseAmount = base.CalculateRental(days);
        return baseAmount + 100;
    }

    public override void DisplayVehicleDetails()
    {
        base.DisplayVehicleDetails();
        Console.WriteLine("Helmet Charge: Rs. 100");
    }
}

class Truck : Vehicle1
{
    public Truck(int id, string name, decimal price)
        : base(id, name, price) { }

    public override decimal CalculateRental(int days)
    {
        decimal baseAmount = base.CalculateRental(days);
        return baseAmount + 1000;
    }

    public override void DisplayVehicleDetails()
    {
        base.DisplayVehicleDetails();
        Console.WriteLine("Loading Charge: Rs. 1000");
    }
}

class Program6
{
    static void Main()
    {
        try
        {
            Vehicle1 v1 = new Car(101, "BMW", 1500);
            Vehicle1 v2 = new Bike(102, "Royal Enfield", 500);
            Vehicle1 v3 = new Truck(103, "Tata Truck", 3000);

            Console.WriteLine("========== CAR ==========");
            v1.DisplayVehicleDetails();
            Console.WriteLine("Total Rental: Rs. " + v1.CalculateRental(2));

            Console.WriteLine("\n========== BIKE ==========");
            v2.DisplayVehicleDetails();
            Console.WriteLine("Total Rental: Rs. " + v2.CalculateRental(2));

            Console.WriteLine("\n========== TRUCK ==========");
            v3.DisplayVehicleDetails();
            Console.WriteLine("Total Rental: Rs. " + v3.CalculateRental(2));
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine("Validation Error: " + ex.Message);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Unexpected Error: " + ex.Message);
        }
    }
}
class ImplicitTypeCasting
{
    static void Main()
    {
        // 1. byte to int
        byte a = 10;
        int b = a;

        Console.WriteLine("1. Byte to Int");
        Console.WriteLine("Original Byte Value: " + a);
        Console.WriteLine("Converted Int Value: " + b);


        // 2. int to long
        int c = 1000;
        long d = c;

        Console.WriteLine("\n2. Int to Long");
        Console.WriteLine("Original Int Value: " + c);
        Console.WriteLine("Converted Long Value: " + d);


        // 3. int to double
        int e = 500;
        double f = e;

        Console.WriteLine("\n3. Int to Double");
        Console.WriteLine("Original Int Value: " + e);
        Console.WriteLine("Converted Double Value: " + f);


        // 4. char to int
        char ch = 'A';
        int ascii = ch;

        Console.WriteLine("\n4. Char to Int");
        Console.WriteLine("Original Char Value: " + ch);
        Console.WriteLine("Converted Int Value: " + ascii);
    }
}


class ExplicitTypeCasting
{
    static void Main()
    {
        // 1. Double to Int
        double a = 10.75;
        int b = (int)a;

        Console.WriteLine("1. Double to Int");
        Console.WriteLine("Before Conversion: " + a);
        Console.WriteLine("After Conversion: " + b);


        // 2. Decimal to Int
        decimal c = 25.89m;
        int d = (int)c;

        Console.WriteLine("\n2. Decimal to Int");
        Console.WriteLine("Before Conversion: " + c);
        Console.WriteLine("After Conversion: " + d);


        // 3. Long to Int
        long e = 100000;
        int f = (int)e;

        Console.WriteLine("\n3. Long to Int");
        Console.WriteLine("Before Conversion: " + e);
        Console.WriteLine("After Conversion: " + f);


        // 4. Int to Char
        int g = 65;
        char h = (char)g;

        Console.WriteLine("\n4. Int to Char");
        Console.WriteLine("Before Conversion: " + g);
        Console.WriteLine("After Conversion: " + h);
    }
}


class UpcastVehicle
{
    public int VehicleId { get; set; }
    public string VehicleName { get; set; }
    public decimal RentalPricePerDay { get; set; }

    public UpcastVehicle(int id, string name, decimal price)
    {
        VehicleId = id;
        VehicleName = name;
        RentalPricePerDay = price;
    }

    public virtual decimal CalculateRental(int days)
    {
        return RentalPricePerDay * days;
    }

    public virtual void DisplayVehicleDetails()
    {
        Console.WriteLine("Vehicle ID: " + VehicleId);
        Console.WriteLine("Vehicle Name: " + VehicleName);
        Console.WriteLine("Rental Price: Rs. " + RentalPricePerDay);
    }
}

// Child Class 1
class UpcastCar : UpcastVehicle
{
    public UpcastCar(int id, string name, decimal price)
        : base(id, name, price)
    {
    }

    public override decimal CalculateRental(int days)
    {
        decimal amount = base.CalculateRental(days);
        return amount + 500;
    }

    public override void DisplayVehicleDetails()
    {
        base.DisplayVehicleDetails();
        Console.WriteLine("Insurance Charge: Rs. 500");
    }
}

// Child Class 2
class UpcastBike : UpcastVehicle
{
    public UpcastBike(int id, string name, decimal price)
        : base(id, name, price)
    {
    }

    public override decimal CalculateRental(int days)
    {
        decimal amount = base.CalculateRental(days);
        return amount + 100;
    }

    public override void DisplayVehicleDetails()
    {
        base.DisplayVehicleDetails();
        Console.WriteLine("Helmet Charge: Rs. 100");
    }
}

// Child Class 3
class UpcastTruck : UpcastVehicle
{
    public UpcastTruck(int id, string name, decimal price)
        : base(id, name, price)
    {
    }

    public override decimal CalculateRental(int days)
    {
        decimal amount = base.CalculateRental(days);
        return amount + 1000;
    }

    public override void DisplayVehicleDetails()
    {
        base.DisplayVehicleDetails();
        Console.WriteLine("Loading Charge: Rs. 1000");
    }
}

class Program7
{
    static void Main()
    {
        // Creating subclass objects and upcasting

        UpcastVehicle v1 = new UpcastCar(101, "BMW", 1500);

        UpcastVehicle v2 = new UpcastBike(102, "Royal Enfield", 500);

        UpcastVehicle v3 = new UpcastTruck(103, "Tata Truck", 3000);


        // Car Details
        Console.WriteLine("========== CAR ==========");
        v1.DisplayVehicleDetails();
        Console.WriteLine("Total Rental: Rs. " + v1.CalculateRental(2));


        // Bike Details
        Console.WriteLine("\n========== BIKE ==========");
        v2.DisplayVehicleDetails();
        Console.WriteLine("Total Rental: Rs. " + v2.CalculateRental(2));


        // Truck Details
        Console.WriteLine("\n========== TRUCK ==========");
        v3.DisplayVehicleDetails();
        Console.WriteLine("Total Rental: Rs. " + v3.CalculateRental(2));
    }
}

class DowncastVehicle
{
    public int VehicleId { get; set; }
    public string VehicleName { get; set; }
    public decimal RentalPricePerDay { get; set; }

    public DowncastVehicle(int id, string name, decimal price)
    {
        VehicleId = id;
        VehicleName = name;
        RentalPricePerDay = price;
    }

    public virtual void DisplayDetails()
    {
        Console.WriteLine("Vehicle ID: " + VehicleId);
        Console.WriteLine("Vehicle Name: " + VehicleName);
        Console.WriteLine("Rental Price: Rs. " + RentalPricePerDay);
    }
}

// Car Child Class
class DowncastCar : DowncastVehicle
{
    public string CarType { get; set; }

    public DowncastCar(int id, string name, decimal price, string carType)
        : base(id, name, price)
    {
        CarType = carType;
    }

    public void DisplayCarDetails()
    {
        Console.WriteLine("Car Type: " + CarType);
    }

    public override void DisplayDetails()
    {
        base.DisplayDetails();
        Console.WriteLine("Vehicle Type: Car");
    }
}

// Bike Child Class
class DowncastBike : DowncastVehicle
{
    public int EngineCC { get; set; }

    public DowncastBike(int id, string name, decimal price, int engineCC)
        : base(id, name, price)
    {
        EngineCC = engineCC;
    }

    public void DisplayBikeDetails()
    {
        Console.WriteLine("Engine CC: " + EngineCC);
    }

    public override void DisplayDetails()
    {
        base.DisplayDetails();
        Console.WriteLine("Vehicle Type: Bike");
    }
}

// Truck Child Class
class DowncastTruck : DowncastVehicle
{
    public int LoadCapacity { get; set; }

    public DowncastTruck(int id, string name, decimal price, int capacity)
        : base(id, name, price)
    {
        LoadCapacity = capacity;
    }

    public void DisplayTruckDetails()
    {
        Console.WriteLine("Load Capacity: " + LoadCapacity + " Tons");
    }

    public override void DisplayDetails()
    {
        base.DisplayDetails();
        Console.WriteLine("Vehicle Type: Truck");
    }
}

class Program8
{
    static void Main()
    {
        // Creating child objects and upcasting

        DowncastVehicle v1 =
            new DowncastCar(101, "BMW", 1500, "Luxury");

        DowncastVehicle v2 =
            new DowncastBike(102, "Royal Enfield", 500, 350);

        DowncastVehicle v3 =
            new DowncastTruck(103, "Tata Truck", 3000, 10);


        // 1. Downcasting Car using is operator

        Console.WriteLine("========== CAR ==========");

        if (v1 is DowncastCar)
        {
            DowncastCar car = (DowncastCar)v1;

            car.DisplayDetails();
            car.DisplayCarDetails();
        }
        else
        {
            Console.WriteLine("Invalid Car Conversion!");
        }


        // 2. Downcasting Bike using pattern matching

        Console.WriteLine("\n========== BIKE ==========");

        if (v2 is DowncastBike bike)
        {
            bike.DisplayDetails();
            bike.DisplayBikeDetails();
        }
        else
        {
            Console.WriteLine("Invalid Bike Conversion!");
        }


        // 3. Downcasting Truck using pattern matching

        Console.WriteLine("\n========== TRUCK ==========");

        if (v3 is DowncastTruck truck)
        {
            truck.DisplayDetails();
            truck.DisplayTruckDetails();
        }
        else
        {
            Console.WriteLine("Invalid Truck Conversion!");
        }
        // 4. Invalid Downcasting Example

        Console.WriteLine("\n========== INVALID CONVERSION ==========");

        if (v1 is DowncastBike invalidBike)
        {
            invalidBike.DisplayBikeDetails();
        }
        else
        {
            Console.WriteLine("Cannot convert Car object into Bike reference!");
        }
    }
}
using System;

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

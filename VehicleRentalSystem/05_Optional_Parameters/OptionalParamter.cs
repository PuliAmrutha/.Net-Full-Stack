using System;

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

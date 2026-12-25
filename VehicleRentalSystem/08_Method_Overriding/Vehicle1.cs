using System;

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

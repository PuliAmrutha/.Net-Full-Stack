using System;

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

using System;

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

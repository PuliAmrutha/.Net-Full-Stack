using System;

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

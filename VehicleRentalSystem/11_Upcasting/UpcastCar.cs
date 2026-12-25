using System;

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

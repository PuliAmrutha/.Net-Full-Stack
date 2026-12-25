using System;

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

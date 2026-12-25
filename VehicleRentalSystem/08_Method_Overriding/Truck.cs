using System;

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

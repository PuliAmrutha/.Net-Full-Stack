using System;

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

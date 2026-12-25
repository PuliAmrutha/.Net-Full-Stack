using System;

class Car : Vehicle1
{
    public Car(int id, string name, decimal price)
        : base(id, name, price) { }

    public override decimal CalculateRental(int days)
    {
        decimal baseAmount = base.CalculateRental(days);
        return baseAmount + 500;
    }

    public override void DisplayVehicleDetails()
    {
        base.DisplayVehicleDetails();
        Console.WriteLine("Insurance Charge: Rs. 500");
    }
}

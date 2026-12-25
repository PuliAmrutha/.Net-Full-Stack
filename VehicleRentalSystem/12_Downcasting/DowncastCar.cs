using System;

class DowncastCar : DowncastVehicle
{
    public string CarType { get; set; }

    public DowncastCar(int id, string name, decimal price, string carType)
        : base(id, name, price)
    {
        CarType = carType;
    }

    public void DisplayCarDetails()
    {
        Console.WriteLine("Car Type: " + CarType);
    }

    public override void DisplayDetails()
    {
        base.DisplayDetails();
        Console.WriteLine("Vehicle Type: Car");
    }
}

using System;

class DowncastTruck : DowncastVehicle
{
    public int LoadCapacity { get; set; }

    public DowncastTruck(int id, string name, decimal price, int capacity)
        : base(id, name, price)
    {
        LoadCapacity = capacity;
    }

    public void DisplayTruckDetails()
    {
        Console.WriteLine("Load Capacity: " + LoadCapacity + " Tons");
    }

    public override void DisplayDetails()
    {
        base.DisplayDetails();
        Console.WriteLine("Vehicle Type: Truck");
    }
}

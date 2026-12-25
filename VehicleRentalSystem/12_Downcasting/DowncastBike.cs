using System;

class DowncastBike : DowncastVehicle
{
    public int EngineCC { get; set; }

    public DowncastBike(int id, string name, decimal price, int engineCC)
        : base(id, name, price)
    {
        EngineCC = engineCC;
    }

    public void DisplayBikeDetails()
    {
        Console.WriteLine("Engine CC: " + EngineCC);
    }

    public override void DisplayDetails()
    {
        base.DisplayDetails();
        Console.WriteLine("Vehicle Type: Bike");
    }
}

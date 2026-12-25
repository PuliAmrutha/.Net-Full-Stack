using System;

class Program7
{
    static void Main()
    {
        // Creating subclass objects and upcasting

        UpcastVehicle v1 = new UpcastCar(101, "BMW", 1500);

        UpcastVehicle v2 = new UpcastBike(102, "Royal Enfield", 500);

        UpcastVehicle v3 = new UpcastTruck(103, "Tata Truck", 3000);


        // Car Details
        Console.WriteLine("========== CAR ==========");
        v1.DisplayVehicleDetails();
        Console.WriteLine("Total Rental: Rs. " + v1.CalculateRental(2));


        // Bike Details
        Console.WriteLine("\n========== BIKE ==========");
        v2.DisplayVehicleDetails();
        Console.WriteLine("Total Rental: Rs. " + v2.CalculateRental(2));


        // Truck Details
        Console.WriteLine("\n========== TRUCK ==========");
        v3.DisplayVehicleDetails();
        Console.WriteLine("Total Rental: Rs. " + v3.CalculateRental(2));
    }
}

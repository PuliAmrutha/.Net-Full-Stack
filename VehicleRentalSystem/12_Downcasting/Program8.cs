using System;

class Program8
{
    static void Main()
    {
        // Creating child objects and upcasting

        DowncastVehicle v1 =
            new DowncastCar(101, "BMW", 1500, "Luxury");

        DowncastVehicle v2 =
            new DowncastBike(102, "Royal Enfield", 500, 350);

        DowncastVehicle v3 =
            new DowncastTruck(103, "Tata Truck", 3000, 10);


        // 1. Downcasting Car using is operator

        Console.WriteLine("========== CAR ==========");

        if (v1 is DowncastCar)
        {
            DowncastCar car = (DowncastCar)v1;

            car.DisplayDetails();
            car.DisplayCarDetails();
        }
        else
        {
            Console.WriteLine("Invalid Car Conversion!");
        }


        // 2. Downcasting Bike using pattern matching

        Console.WriteLine("\n========== BIKE ==========");

        if (v2 is DowncastBike bike)
        {
            bike.DisplayDetails();
            bike.DisplayBikeDetails();
        }
        else
        {
            Console.WriteLine("Invalid Bike Conversion!");
        }


        // 3. Downcasting Truck using pattern matching

        Console.WriteLine("\n========== TRUCK ==========");

        if (v3 is DowncastTruck truck)
        {
            truck.DisplayDetails();
            truck.DisplayTruckDetails();
        }
        else
        {
            Console.WriteLine("Invalid Truck Conversion!");
        }
        // 4. Invalid Downcasting Example

        Console.WriteLine("\n========== INVALID CONVERSION ==========");

        if (v1 is DowncastBike invalidBike)
        {
            invalidBike.DisplayBikeDetails();
        }
        else
        {
            Console.WriteLine("Cannot convert Car object into Bike reference!");
        }
    }
}

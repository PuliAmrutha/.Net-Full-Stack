using System;

class Program6
{
    static void Main()
    {
        try
        {
            Vehicle1 v1 = new Car(101, "BMW", 1500);
            Vehicle1 v2 = new Bike(102, "Royal Enfield", 500);
            Vehicle1 v3 = new Truck(103, "Tata Truck", 3000);

            Console.WriteLine("========== CAR ==========");
            v1.DisplayVehicleDetails();
            Console.WriteLine("Total Rental: Rs. " + v1.CalculateRental(2));

            Console.WriteLine("\n========== BIKE ==========");
            v2.DisplayVehicleDetails();
            Console.WriteLine("Total Rental: Rs. " + v2.CalculateRental(2));

            Console.WriteLine("\n========== TRUCK ==========");
            v3.DisplayVehicleDetails();
            Console.WriteLine("Total Rental: Rs. " + v3.CalculateRental(2));
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine("Validation Error: " + ex.Message);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Unexpected Error: " + ex.Message);
        }
    }
}

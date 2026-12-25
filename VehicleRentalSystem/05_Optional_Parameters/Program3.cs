using System;

class Program3
{
    static void Main()
    {
        OptionalParamter v1 = new OptionalParamter();

        // 1. Using only required parameters
        v1.BookVehicle(101, "Amrutha");

        Console.WriteLine();

        // 2. Providing all parameters
        v1.BookVehicle(102, "Ravi", 5, true, 10);

        Console.WriteLine();

        // 3. Using named arguments
        v1.BookVehicle(
            vehicleId: 103,
            customerName: "Priya",
            rentalDays: 7,
            insuranceRequired: true,
            discountPercentage: 15);

        Console.WriteLine();

        // 4. Skipping optional parameters using named arguments
        v1.BookVehicle(
            vehicleId: 104,
            customerName: "Krishna",
            insuranceRequired: true);
    }
}

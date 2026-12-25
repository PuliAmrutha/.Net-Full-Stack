using System;

class InParameters
{
    public void DisplayRentalPrice(in decimal rentalPrice)
    {
        Console.WriteLine("Rental Price: " + rentalPrice);
    }
}

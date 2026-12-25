using System;

class RentalConfiguration
{
    public string CompanyName { get; set; }
    public int GSTRate { get; set; }

    // Private Constructor
    private RentalConfiguration()
    {
        CompanyName = "Amrutha Vehicle Rentals";
        GSTRate = 18;
    }

    // Static method to create and return an object
    public static RentalConfiguration CreateConfiguration()
    {
        return new RentalConfiguration();
    }
}

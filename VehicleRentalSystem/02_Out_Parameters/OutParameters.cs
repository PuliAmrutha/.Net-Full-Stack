using System;

class OutParameters
{
    public void CalculateRentalBill(decimal RentalPricePerDay, int NumberofRentalDays, out decimal BaseRentalAmount, out decimal GSTAmount, out decimal FinalRentalAmount)
    {
        BaseRentalAmount = RentalPricePerDay * NumberofRentalDays;
        GSTAmount = BaseRentalAmount * 18 / 100;
        FinalRentalAmount = BaseRentalAmount + GSTAmount;
    }
}

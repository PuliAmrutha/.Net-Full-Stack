using System;

class ParamsParameter
{
    public decimal CalculateTotalAdditionalCharges(params decimal[] charges)
    {
        decimal total = 0;

        foreach (decimal charge in charges)
        {
            total += charge;
        }

        return total;
    }
    static void Main()
    {
        ParamsParameter pp1 = new ParamsParameter();

        // Zero arguments
        decimal total1 = pp1.CalculateTotalAdditionalCharges();
        Console.WriteLine("Zero Charges: Rs. " + total1);

        // Two arguments
        decimal total2 = pp1.CalculateTotalAdditionalCharges(100, 500);
        Console.WriteLine("Two Charges: Rs. " + total2);

        // Three arguments
        decimal total3 = pp1.CalculateTotalAdditionalCharges(100, 500, 200);
        Console.WriteLine("Three Charges: Rs. " + total3);

        // Five arguments
        decimal total5 = pp1.CalculateTotalAdditionalCharges(100, 500, 200, 300, 400);
        Console.WriteLine("Five Charges: Rs. " + total5);
    }

}

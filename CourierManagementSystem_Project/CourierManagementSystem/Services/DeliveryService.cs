using CourierManagement.Interfaces;
using CourierManagement.Models;

namespace CourierManagement.Services;

public class DeliveryService
{
    public (decimal Subtotal, decimal GSTAmount, decimal FinalAmount) CalculateShipmentBill(
        decimal deliveryCharge, decimal insuranceCharge, decimal customsCharge)
    {
        if (deliveryCharge < 0 || insuranceCharge < 0 || customsCharge < 0)
            throw new ArgumentException("Charges cannot be negative.");

        decimal subtotal = deliveryCharge + insuranceCharge + customsCharge;
        decimal gst = subtotal * 0.18m;
        return (subtotal, gst, subtotal + gst);
    }

    public void Track(ITrackable shipment)
    {
        shipment.TrackShipment();
        Console.WriteLine($"Current location: {shipment.GetCurrentLocation()}");
    }

    public void Deliver(IDeliverable shipment) => shipment.DeliverShipment();

    public void DisplayInsurance(IInsurable shipment) => shipment.DisplayInsuranceDetails();
}

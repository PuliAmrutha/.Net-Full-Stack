using CourierManagement.Interfaces;

namespace CourierManagement.Models;

public class InternationalShipment : Shipment, ITrackable, IInsurable, IDeliverable
{
    public string DestinationCountry { get; set; }
    public decimal CustomsCharge { get; set; }
    public decimal InternationalShippingCharge { get; set; }

    public InternationalShipment(int shipmentId, string senderName, string receiverName,
        string source, string destination, double weight, string destinationCountry,
        decimal customsCharge, decimal internationalShippingCharge)
        : base(shipmentId, senderName, receiverName, source, destination, weight)
    {
        DestinationCountry = destinationCountry;
        CustomsCharge = customsCharge;
        InternationalShippingCharge = internationalShippingCharge;
    }

    public override decimal CalculateDeliveryCharge() =>
        ((decimal)Weight * 500m) + CustomsCharge + InternationalShippingCharge;

    public override void DisplayShipmentDetails()
    {
        base.DisplayShipmentDetails();
        Console.WriteLine($"Shipment Type           : International");
        Console.WriteLine($"Destination Country     : {DestinationCountry}");
        Console.WriteLine($"Customs Charge          : Rs. {CustomsCharge:F2}");
        Console.WriteLine($"International Shipping  : Rs. {InternationalShippingCharge:F2}");
    }

    public void TrackShipment() => Console.WriteLine($"Tracking international shipment {ShipmentId}.");
    public string GetCurrentLocation() => $"{Source} -> {Destination}, {DestinationCountry}";
    public decimal CalculateInsurance() => (decimal)Weight * 10m;
    public void DisplayInsuranceDetails() => Console.WriteLine($"Insurance Charge: Rs. {CalculateInsurance():F2}");
    public void DeliverShipment()
    {
        UpdateDeliveryStatus("Out for Delivery");
        Console.WriteLine("International shipment marked out for delivery.");
    }
}

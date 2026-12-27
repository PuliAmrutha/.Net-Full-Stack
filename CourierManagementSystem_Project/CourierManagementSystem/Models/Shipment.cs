namespace CourierManagement.Models;

public class Shipment
{
    public int ShipmentId { get; set; }
    public string SenderName { get; set; }
    public string ReceiverName { get; set; }
    public string Source { get; set; }
    public string Destination { get; set; }
    public double Weight { get; set; }
    public DateTime BookingDate { get; set; }
    public string DeliveryStatus { get; private set; }

    public Shipment(int shipmentId, string senderName, string receiverName,
        string source, string destination, double weight)
    {
        ShipmentId = shipmentId;
        SenderName = senderName;
        ReceiverName = receiverName;
        Source = source;
        Destination = destination;
        Weight = weight;
        BookingDate = DateTime.Now;
        DeliveryStatus = "Booked";
    }

    public virtual decimal CalculateDeliveryCharge() => (decimal)Weight * 50m;

    public virtual void DisplayShipmentDetails()
    {
        Console.WriteLine($"""
            Shipment ID       : {ShipmentId}
            Sender            : {SenderName}
            Receiver          : {ReceiverName}
            Source            : {Source}
            Destination       : {Destination}
            Weight            : {Weight:F2} kg
            Booking Date      : {BookingDate:g}
            Delivery Status   : {DeliveryStatus}
            Delivery Charge   : Rs. {CalculateDeliveryCharge():F2}
            """);
    }

    public virtual void UpdateDeliveryStatus(string status)
    {
        string[] allowedStatuses = { "Booked", "In Transit", "Out for Delivery", "Delivered", "Cancelled" };
        if (!allowedStatuses.Contains(status, StringComparer.OrdinalIgnoreCase))
            throw new ArgumentException("Invalid delivery status.");

        DeliveryStatus = allowedStatuses.First(s => s.Equals(status, StringComparison.OrdinalIgnoreCase));
    }
}

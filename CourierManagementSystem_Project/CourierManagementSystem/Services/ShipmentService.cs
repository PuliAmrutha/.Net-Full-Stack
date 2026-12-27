using CourierManagement.Exceptions;
using CourierManagement.Models;

namespace CourierManagement.Services;

public class ShipmentService
{
    private readonly Shipment?[] _shipments = new Shipment[100];
    private int _shipmentCount;
    private readonly Customer?[] _customers = new Customer[100];
    private int _customerCount;
    private int _nextShipmentId = 1001;
    private int _nextCustomerId = 1;

    public int ShipmentCount => _shipmentCount;

    public Customer RegisterCustomer(string name, string email, string phone, string address)
    {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Customer name and email are required.");
        if (_customerCount >= _customers.Length)
            throw new InvalidOperationException("Customer storage is full.");

        var customer = new Customer(_nextCustomerId++, name, email, phone, address);
        _customers[_customerCount++] = customer;
        return customer;
    }

    public Shipment BookDomestic(string sender, string receiver, string source,
        string destination, double weight, double distance, string state)
    {
        ValidateBooking(weight, source, destination);
        EnsureBookingCapacity();
        var shipment = new DomesticShipment(_nextShipmentId++, sender, receiver,
            source, destination, weight, distance, state);
        _shipments[_shipmentCount++] = shipment;
        return shipment;
    }

    public Shipment BookInternational(string sender, string receiver, string source,
        string destination, double weight, string country, decimal customs, decimal shipping)
    {
        ValidateBooking(weight, source, destination);
        EnsureBookingCapacity();
        var shipment = new InternationalShipment(_nextShipmentId++, sender, receiver,
            source, destination, weight, country, customs, shipping);
        _shipments[_shipmentCount++] = shipment;
        return shipment;
    }

    public Shipment BookExpress(string sender, string receiver, string source,
        string destination, double weight, double distance, string state,
        string priority, int expectedHours)
    {
        ValidateBooking(weight, source, destination);
        EnsureBookingCapacity();
        var shipment = new ExpressShipment(_nextShipmentId++, sender, receiver,
            source, destination, weight, distance, state, priority, expectedHours);
        _shipments[_shipmentCount++] = shipment;
        return shipment;
    }

    private static void ValidateBooking(double weight, string source, string destination)
    {
        if (weight <= 0 || weight > 50)
            throw new InvalidWeightException("Package weight must be greater than 0 and not exceed 50 kg.");
        if (string.IsNullOrWhiteSpace(destination) ||
            string.IsNullOrWhiteSpace(source) ||
            source.Equals(destination, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDestinationException("Please provide a valid shipment destination.");
    }

    private void EnsureBookingCapacity()
    {
        if (_shipmentCount >= 20)
            throw new DeliveryLimitExceededException("Daily shipment booking limit exceeded.");
        if (_shipmentCount >= _shipments.Length)
            throw new InvalidOperationException("Shipment storage is full.");
    }

    public Shipment FindShipment(int id)
    {
        foreach (Shipment? shipment in _shipments)
            if (shipment?.ShipmentId == id)
                return shipment;

        throw new ShipmentNotFoundException("Shipment not found. Please enter a valid shipment ID.");
    }

    public void DisplayAllShipments()
    {
        if (_shipmentCount == 0)
        {
            Console.WriteLine("No shipments booked yet.");
            return;
        }

        for (int i = 0; i < _shipmentCount; i++)
        {
            Console.WriteLine("\n------------------------------");
            _shipments[i]!.DisplayShipmentDetails();
        }
    }

    public void DisplayShipment(int id) => FindShipment(id).DisplayShipmentDetails();

    // Early binding: the compiler chooses an overload from its parameter list.
    public decimal CalculateCharge(double weight) => (decimal)weight * 50m;
    public decimal CalculateCharge(double weight, double distance) =>
        ((decimal)weight * 50m) + ((decimal)distance * 0.5m);
    public decimal CalculateCharge(double weight, double distance, decimal insuranceCharge) =>
        CalculateCharge(weight, distance) + insuranceCharge;

    public (int TotalShipments, int DeliveredShipments, int PendingShipments, int CancelledShipments)
        GetShipmentStatistics()
    {
        int delivered = 0, cancelled = 0, pending = 0;
        for (int i = 0; i < _shipmentCount; i++)
        {
            string status = _shipments[i]!.DeliveryStatus;
            if (status == "Delivered") delivered++;
            else if (status == "Cancelled") cancelled++;
            else pending++;
        }
        return (_shipmentCount, delivered, pending, cancelled);
    }

    public void DemonstrateDynamic(dynamic value)
    {
        Console.WriteLine($"Value: {value}");
        Console.WriteLine($"Runtime type: {((object)value)?.GetType().Name ?? "null"}");
    }

    public void DemonstrateInvalidDynamicAccess()
    {
        dynamic value = 25;
        try
        {
            Console.WriteLine(value.NonExistingMember);
        }
        catch (Microsoft.CSharp.RuntimeBinder.RuntimeBinderException ex)
        {
            Console.WriteLine($"Dynamic binding error handled: {ex.Message}");
        }
    }
}

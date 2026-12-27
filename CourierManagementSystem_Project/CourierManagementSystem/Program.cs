using CourierManagement.Exceptions;
using CourierManagement.Interfaces;
using CourierManagement.Models;
using CourierManagement.Services;
using CourierManagement.Utilities;

namespace CourierManagementSystem;

internal class Program
{
    private static readonly ShipmentService ShipmentService = new();
    private static readonly DeliveryService DeliveryService = new();

    private static void Main()
    {
        Console.WriteLine("========================================");
        Console.WriteLine("     COURIER AND LOGISTICS SYSTEM");
        Console.WriteLine("========================================");

        bool running = true;
        while (running)
        {
            ShowMenu();
            int choice = InputHelper.ReadInt("Enter your choice: ");

            try
            {
                switch (choice)
                {
                    case 1: RegisterCustomer(); break;
                    case 2: BookDomestic(); break;
                    case 3: BookInternational(); break;
                    case 4: BookExpress(); break;
                    case 5: ShipmentService.DisplayAllShipments(); break;
                    case 6: TrackShipment(); break;
                    case 7: CalculateCharges(); break;
                    case 8: CalculateDimensions(); break;
                    case 9: UpdateStatus(); break;
                    case 10: CancelShipment(); break;
                    case 11: DisplayStatistics(); break;
                    case 12:
                        running = false;
                        Console.WriteLine("Thank you for using Courier Management System.");
                        break;
                    default: Console.WriteLine("Choose a number from 1 to 12."); break;
                }
            }
            catch (InvalidWeightException ex) { Console.WriteLine($"InvalidWeightException: {ex.Message}"); }
            catch (ShipmentNotFoundException ex) { Console.WriteLine($"ShipmentNotFoundException: {ex.Message}"); }
            catch (InvalidDestinationException ex) { Console.WriteLine($"InvalidDestinationException: {ex.Message}"); }
            catch (DeliveryLimitExceededException ex) { Console.WriteLine($"DeliveryLimitExceededException: {ex.Message}"); }
            catch (ArgumentException ex) { Console.WriteLine($"Invalid input: {ex.Message}"); }
            catch (Exception ex) when (ex is FormatException or OverflowException or DivideByZeroException)
            {
                Console.WriteLine($"Input/calculation error: {ex.Message}");
            }
            catch (Exception ex) { Console.WriteLine($"Unexpected error handled: {ex.Message}"); }
            finally { Console.WriteLine("\nOperation completed.\n"); }
        }
    }

    private static void ShowMenu()
    {
        Console.WriteLine("""

            1. Register Customer
            2. Book Domestic Shipment
            3. Book International Shipment
            4. Book Express Shipment
            5. Display All Shipments
            6. Track Shipment
            7. Calculate Delivery Charges
            8. Calculate Package Dimensions
            9. Update Delivery Status
            10. Cancel Shipment
            11. Display Shipment Statistics
            12. Exit
            """);
    }

    private static void RegisterCustomer()
    {
        Customer customer = ShipmentService.RegisterCustomer(
            InputHelper.ReadRequiredString("Customer name: "),
            InputHelper.ReadRequiredString("Email: "),
            InputHelper.ReadRequiredString("Phone number: "),
            InputHelper.ReadRequiredString("Address: "));
        Console.WriteLine($"Customer registered. Customer ID: {customer.CustomerId}");
        Console.WriteLine(customer);
    }

    private static void ReadCommonDetails(out string sender, out string receiver,
        out string source, out string destination, out double weight)
    {
        sender = InputHelper.ReadRequiredString("Sender name: ");
        receiver = InputHelper.ReadRequiredString("Receiver name: ");
        source = InputHelper.ReadRequiredString("Source: ");
        destination = InputHelper.ReadRequiredString("Destination: ");
        weight = InputHelper.ReadDouble("Package weight (kg): ");
    }

    private static void BookDomestic()
    {
        ReadCommonDetails(out string sender, out string receiver, out string source,
            out string destination, out double weight);
        double distance = InputHelper.ReadDouble("Distance (km): ");
        string state = InputHelper.ReadRequiredString("State: ");

        Shipment shipment = ShipmentService.BookDomestic(sender, receiver, source,
            destination, weight, distance, state);
        ShowBookingConfirmation(shipment);
    }

    private static void BookInternational()
    {
        ReadCommonDetails(out string sender, out string receiver, out string source,
            out string destination, out double weight);
        string country = InputHelper.ReadRequiredString("Destination country: ");
        decimal customs = InputHelper.ReadDecimal("Customs charge: ");
        decimal shipping = InputHelper.ReadDecimal("International shipping charge: ");

        Shipment shipment = ShipmentService.BookInternational(sender, receiver, source,
            destination, weight, country, customs, shipping);
        ShowBookingConfirmation(shipment);
    }

    private static void BookExpress()
    {
        ReadCommonDetails(out string sender, out string receiver, out string source,
            out string destination, out double weight);
        double distance = InputHelper.ReadDouble("Distance (km): ");
        string state = InputHelper.ReadRequiredString("State: ");
        string priority = InputHelper.ReadRequiredString("Priority level: ");
        int hours = InputHelper.ReadInt("Expected delivery hours: ");

        Shipment shipment = ShipmentService.BookExpress(sender, receiver, source,
            destination, weight, distance, state, priority, hours);
        ShowBookingConfirmation(shipment);
    }

    private static void ShowBookingConfirmation(Shipment shipment)
    {
        Console.WriteLine("\nShipment booked successfully!");
        shipment.DisplayShipmentDetails();

        decimal insurance = shipment is IInsurable insurable ? insurable.CalculateInsurance() : 0m;
        decimal customs = shipment is InternationalShipment international ? international.CustomsCharge : 0m;
        var bill = DeliveryService.CalculateShipmentBill(shipment.CalculateDeliveryCharge(), insurance, customs);

        Console.WriteLine("\n--------------- INVOICE ---------------");
        Console.WriteLine($"Delivery Charge : Rs. {shipment.CalculateDeliveryCharge():F2}");
        Console.WriteLine($"Insurance       : Rs. {insurance:F2}");
        Console.WriteLine($"Customs         : Rs. {customs:F2}");
        Console.WriteLine($"Subtotal        : Rs. {bill.Subtotal:F2}");
        Console.WriteLine($"GST (18%)       : Rs. {bill.GSTAmount:F2}");
        Console.WriteLine($"Final Amount    : Rs. {bill.FinalAmount:F2}");

        var tracking = new TrackingDetails(shipment.ShipmentId,
            $"{shipment.Source} -> {shipment.Destination}", shipment.DeliveryStatus, DateTime.Now);
        Console.WriteLine($"Tracking record : {tracking}");
    }

    private static void TrackShipment()
    {
        int id = InputHelper.ReadInt("Enter shipment ID: ");
        Shipment shipment = ShipmentService.FindShipment(id);

        if (shipment is ITrackable trackable)
            DeliveryService.Track(trackable);
        else
            Console.WriteLine($"Current location: {shipment.Source} -> {shipment.Destination}");

        ShipmentService.DisplayShipment(id);
    }

    private static void CalculateCharges()
    {
        double weight = InputHelper.ReadDouble("Weight (kg): ");
        double distance = InputHelper.ReadDouble("Distance (km): ");
        decimal insurance = InputHelper.ReadDecimal("Insurance charge: ");

        Console.WriteLine($"Charge (weight)                 : Rs. {ShipmentService.CalculateCharge(weight):F2}");
        Console.WriteLine($"Charge (weight + distance)      : Rs. {ShipmentService.CalculateCharge(weight, distance):F2}");
        Console.WriteLine($"Charge (weight + distance + ins): Rs. {ShipmentService.CalculateCharge(weight, distance, insurance):F2}");

        // Late binding: derived objects are held in base-class references.
        Shipment[] examples =
        {
            new DomesticShipment(0, "Demo", "Demo", "A", "B", 2, 100, "AP"),
            new InternationalShipment(0, "Demo", "Demo", "A", "B", 2, "USA", 100, 200),
            new ExpressShipment(0, "Demo", "Demo", "A", "B", 2, 100, "AP", "High", 24)
        };
        foreach (Shipment item in examples)
            Console.WriteLine($"{item.GetType().Name}: Rs. {item.CalculateDeliveryCharge():F2}");
    }

    private static void CalculateDimensions()
    {
        var dimensions = new PackageDimensions(
            InputHelper.ReadDouble("Length (cm): "),
            InputHelper.ReadDouble("Width (cm): "),
            InputHelper.ReadDouble("Height (cm): "));
        dimensions.DisplayDimensions();

        PackageDimensions copied = dimensions;
        copied.Length += 10;
        Console.WriteLine("\nAfter changing the copied struct:");
        Console.WriteLine("Original:");
        dimensions.DisplayDimensions();
        Console.WriteLine("Copied:");
        copied.DisplayDimensions();
    }

    private static void UpdateStatus()
    {
        int id = InputHelper.ReadInt("Enter shipment ID: ");
        Shipment shipment = ShipmentService.FindShipment(id);
        string status = InputHelper.ReadRequiredString(
            "New status (Booked/In Transit/Out for Delivery/Delivered/Cancelled): ");
        shipment.UpdateDeliveryStatus(status);
        Console.WriteLine("Shipment status updated.");
    }

    private static void CancelShipment()
    {
        int id = InputHelper.ReadInt("Enter shipment ID: ");
        ShipmentService.FindShipment(id).UpdateDeliveryStatus("Cancelled");
        Console.WriteLine("Shipment cancelled.");
    }

    private static void DisplayStatistics()
    {
        var stats = ShipmentService.GetShipmentStatistics();
        Console.WriteLine($"Total shipments     : {stats.TotalShipments}");
        Console.WriteLine($"Delivered shipments : {stats.DeliveredShipments}");
        Console.WriteLine($"Pending shipments   : {stats.PendingShipments}");
        Console.WriteLine($"Cancelled shipments : {stats.CancelledShipments}");

        var (total, delivered, pending, cancelled) = stats;
        Console.WriteLine($"Deconstructed tuple : {total}, {delivered}, {pending}, {cancelled}");
    }
}

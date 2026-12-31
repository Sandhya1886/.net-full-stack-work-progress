using System.IO;
using Microsoft.CSharp.RuntimeBinder;

using CourierManagement.Models;
using CourierManagement.Interfaces;
using CourierManagement.Services;
using CourierManagement.Exceptions;
using CourierManagement.Utilities;

namespace CourierManagementSystem;

class Program
{
    static ShipmentService shipmentService = new ShipmentService();
    static DeliveryService deliveryService = new DeliveryService();

    static Customer[] customers = new Customer[100];
    static int customerCount = 0;

    static void Main(string[] args)
    {
        customers[customerCount++] =
            new Customer(1, "Ravi Kumar", "ravi@gmail.com",
            "9876543210", "Vijayawada");

        customers[customerCount++] =
            new Customer(2, "Sai Kumar", "sai@gmail.com",
            "9876501234", "Hyderabad");

        bool running = true;

        while (running)
        {
            Console.WriteLine("\n========================================");
            Console.WriteLine("       COURIER AND LOGISTICS SYSTEM");
            Console.WriteLine("========================================");

            Console.WriteLine("1. Register Customer");
            Console.WriteLine("2. Book Domestic Shipment");
            Console.WriteLine("3. Book International Shipment");
            Console.WriteLine("4. Book Express Shipment");
            Console.WriteLine("5. Display All Shipments");
            Console.WriteLine("6. Track Shipment");
            Console.WriteLine("7. Calculate Delivery Charges");
            Console.WriteLine("8. Calculate Package Dimensions");
            Console.WriteLine("9. Update Delivery Status");
            Console.WriteLine("10. Cancel Shipment");
            Console.WriteLine("11. Display Shipment Statistics");
            Console.WriteLine("12. Demonstrate C# Concepts");
            Console.WriteLine("0. Exit");

            int choice = InputHelper.ReadInt(
                "Enter your choice: ", 0, 12);

            try
            {
                switch (choice)
                {
                    case 1:
                        RegisterCustomer();
                        break;

                    case 2:
                        BookDomesticShipment();
                        break;

                    case 3:
                        BookInternationalShipment();
                        break;

                    case 4:
                        BookExpressShipment();
                        break;

                    case 5:
                        shipmentService.DisplayAllShipments();
                        break;

                    case 6:
                        TrackShipment();
                        break;

                    case 7:
                        CalculateCharges();
                        break;

                    case 8:
                        CalculateDimensions();
                        break;

                    case 9:
                        UpdateStatus();
                        break;

                    case 10:
                        CancelShipment();
                        break;

                    case 11:
                        DisplayStatistics();
                        break;

                    case 12:
                        DemonstrateConcepts();
                        break;

                    case 0:
                        running = false;
                        Console.WriteLine("Thank you for using our system!");
                        break;
                }
            }
            catch (InvalidWeightException ex)
            {
                Console.WriteLine("Invalid Weight: " + ex.Message);
            }
            catch (ShipmentNotFoundException ex)
            {
                Console.WriteLine("Shipment Error: " + ex.Message);
            }
            catch (InvalidDestinationException ex)
            {
                Console.WriteLine("Destination Error: " + ex.Message);
            }
            catch (DeliveryLimitExceededException ex)
            {
                Console.WriteLine("Booking Error: " + ex.Message);
            }
            catch (ArgumentException ex) when (
                ex.Message.Contains("status",
                StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Status Error: " + ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                if (choice != 0)
                    Console.WriteLine("\nOperation completed.");
            }
        }
    }

    // 1. Register Customer

    static void RegisterCustomer()
    {
        if (customerCount >= customers.Length)
        {
            Console.WriteLine("Customer storage is full.");
            return;
        }

        string name = InputHelper.ReadRequired("Customer Name: ");
        string email = InputHelper.ReadRequired("Email: ");
        string phone = InputHelper.ReadRequired("Phone Number: ");
        string address = InputHelper.ReadRequired("Address: ");

        Customer customer = new Customer(
            customerCount + 1, name, email, phone, address);

        customers[customerCount++] = customer;

        Console.WriteLine("Customer Registered Successfully!");
        Console.WriteLine(customer);
    }

    // Read common shipment details

    static (string sender, string receiver,
        string source, string destination, double weight)
        ReadShipmentDetails()
    {
        string sender = InputHelper.ReadRequired("Sender Name: ");
        string receiver = InputHelper.ReadRequired("Receiver Name: ");
        string source = InputHelper.ReadRequired("Source: ");
        string destination = InputHelper.ReadRequired("Destination: ");

        if (source.Equals(destination,
            StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidDestinationException(
                "Please provide a valid shipment destination.");
        }

        double weight = InputHelper.ReadWeight();

        return (sender, receiver, source, destination, weight);
    }

    // Common booking and invoice

    static void ConfirmBooking(
        Shipment shipment,
        decimal insurance,
        decimal customs)
    {
        shipmentService.AddShipment(shipment);

        decimal deliveryCharge =
            shipment.CalculateDeliveryCharge();

        var bill = deliveryService.CalculateShipmentBill(
            deliveryCharge, insurance, customs);

        Console.WriteLine("\n========================================");
        Console.WriteLine("       SHIPMENT BOOKING DETAILS");
        Console.WriteLine("========================================");

        shipment.DisplayShipmentDetails();

        Console.WriteLine("\n========================================");
        Console.WriteLine("             SHIPMENT INVOICE");
        Console.WriteLine("========================================");

        Console.WriteLine(
            $"Delivery Charge: Rs. {deliveryCharge}");

        Console.WriteLine(
            $"Insurance Charge: Rs. {insurance}");

        Console.WriteLine(
            $"Customs Charge: Rs. {customs}");

        Console.WriteLine(
            $"Subtotal: Rs. {bill.Subtotal}");

        Console.WriteLine(
            $"GST (18%): Rs. {bill.GSTAmount}");

        Console.WriteLine(
            $"Final Amount: Rs. {bill.FinalAmount}");

        TrackingDetails tracking = new TrackingDetails(
            shipment.ShipmentId,
            shipment.Source,
            shipment.DeliveryStatus,
            DateTime.Now);

        Console.WriteLine("\nTracking Information:");
        Console.WriteLine(tracking);

        Console.WriteLine("\nShipment Booked Successfully!");
    }

    // 2. Domestic Shipment

    static void BookDomesticShipment()
    {
        var data = ReadShipmentDetails();

        double distance =
            InputHelper.ReadPositiveDouble("Distance (km): ");

        string state =
            InputHelper.ReadRequired("State: ");

        DomesticShipment shipment = new DomesticShipment(
            shipmentService.GenerateShipmentId(),
            data.sender,
            data.receiver,
            data.source,
            data.destination,
            data.weight,
            distance,
            state);

        ConfirmBooking(shipment, 0, 0);
    }

    // 3. International Shipment

    static void BookInternationalShipment()
    {
        var data = ReadShipmentDetails();

        string country =
            InputHelper.ReadRequired("Destination Country: ");

        decimal customs =
            InputHelper.ReadDecimal("Customs Charge: ");

        decimal shipping =
            InputHelper.ReadDecimal("International Shipping Charge: ");

        InternationalShipment shipment =
            new InternationalShipment(
                shipmentService.GenerateShipmentId(),
                data.sender,
                data.receiver,
                data.source,
                data.destination,
                data.weight,
                country,
                customs,
                shipping);

        ITrackable trackable = shipment;
        IInsurable insurable = shipment;
        IDeliverable deliverable = shipment;

        Console.WriteLine("\nInterface Demonstration:");

        trackable.TrackShipment();

        Console.WriteLine(
            "Current Location: " + trackable.GetCurrentLocation());

        insurable.DisplayInsuranceDetails();

        decimal insurance = insurable.CalculateInsurance();

        ConfirmBooking(shipment, insurance, customs);
    }

    // 4. Express Shipment

    static void BookExpressShipment()
    {
        var data = ReadShipmentDetails();

        double distance =
            InputHelper.ReadPositiveDouble("Distance (km): ");

        string state =
            InputHelper.ReadRequired("State: ");

        string priority =
            InputHelper.ReadRequired("Priority Level: ");

        int hours =
            InputHelper.ReadInt("Expected Delivery Hours: ", 1, 720);

        ExpressShipment shipment = new ExpressShipment(
            shipmentService.GenerateShipmentId(),
            data.sender,
            data.receiver,
            data.source,
            data.destination,
            data.weight,
            distance,
            state,
            priority,
            hours);

        ITrackable trackable = shipment;
        IDeliverable deliverable = shipment;

        Console.WriteLine("\nInterface Reference:");
        Console.WriteLine(
            "Current Location: " + trackable.GetCurrentLocation());

        ConfirmBooking(shipment, 100, 0);
    }

    // 5. Track Shipment

    static void TrackShipment()
    {
        string id =
            InputHelper.ReadRequired("Enter Shipment ID: ");

        Shipment shipment = shipmentService.FindShipment(id);

        if (shipment is ITrackable trackable)
        {
            trackable.TrackShipment();

            Console.WriteLine(
                "Current Location: " + trackable.GetCurrentLocation());
        }
        else
        {
            Console.WriteLine("Status: " + shipment.DeliveryStatus);
        }
    }

    // 7. Calculate Delivery Charges

    static void CalculateCharges()
    {
        double weight = InputHelper.ReadWeight();

        double distance =
            InputHelper.ReadPositiveDouble("Distance: ");

        Console.WriteLine("\nMethod Overloading Results:");

        Console.WriteLine(
            "Weight Charge: Rs. " +
            shipmentService.CalculateCharge(weight));

        Console.WriteLine(
            "Distance Charge: Rs. " +
            shipmentService.CalculateCharge(weight, distance));

        Console.WriteLine(
            "Insurance Included: Rs. " +
            shipmentService.CalculateCharge(weight, distance, 100));
    }

    // 8. Package Dimensions

    static void CalculateDimensions()
    {
        double length =
            InputHelper.ReadPositiveDouble("Length (cm): ");

        double width =
            InputHelper.ReadPositiveDouble("Width (cm): ");

        double height =
            InputHelper.ReadPositiveDouble("Height (cm): ");

        PackageDimensions dimensions =
            new PackageDimensions(length, width, height);

        PackageDimensions copy = dimensions;

        copy.Length = copy.Length + 10;

        Console.WriteLine("\nOriginal Dimensions:");
        dimensions.DisplayDimensions();

        Console.WriteLine("\nCopied Dimensions:");
        copy.DisplayDimensions();
    }

    // 9. Update Delivery Status

    static void UpdateStatus()
    {
        string id =
            InputHelper.ReadRequired("Enter Shipment ID: ");

        Shipment shipment = shipmentService.FindShipment(id);

        Console.WriteLine("\n1. Booked");
        Console.WriteLine("2. In Transit");
        Console.WriteLine("3. Out for Delivery");
        Console.WriteLine("4. Delivered");
        Console.WriteLine("5. Cancelled");

        int option = InputHelper.ReadInt("Select Status: ", 1, 5);

        string[] statuses =
        {
            "Booked",
            "In Transit",
            "Out for Delivery",
            "Delivered",
            "Cancelled"
        };

        shipment.UpdateDeliveryStatus(statuses[option - 1]);

        Console.WriteLine("Delivery Status Updated Successfully!");
    }

    // 10. Cancel Shipment

    static void CancelShipment()
    {
        string id =
            InputHelper.ReadRequired("Enter Shipment ID: ");

        Shipment shipment = shipmentService.FindShipment(id);

        shipment.UpdateDeliveryStatus("Cancelled");

        Console.WriteLine("Shipment Cancelled Successfully!");
    }

    // 11. Shipment Statistics

    static void DisplayStatistics()
    {
        var statistics = shipmentService.GetShipmentStatistics();

        Console.WriteLine("\n================================");
        Console.WriteLine("       SHIPMENT STATISTICS");
        Console.WriteLine("================================");

        Console.WriteLine("Total Shipments: " + statistics.Total);
        Console.WriteLine("Delivered: " + statistics.Delivered);
        Console.WriteLine("Pending: " + statistics.Pending);
        Console.WriteLine("Cancelled: " + statistics.Cancelled);

        var (total, delivered, pending, cancelled) = statistics;

        Console.WriteLine("\nTuple Deconstruction:");

        Console.WriteLine(
            $"{total}, {delivered}, {pending}, {cancelled}");
    }

    // 12. Demonstrate C# Concepts

    static void DemonstrateConcepts()
    {
        Console.WriteLine("\n===== RECORD DEMONSTRATION =====");

        Customer c1 = new Customer(
            10, "Ravi Kumar", "ravi@gmail.com",
            "9999999999", "Vijayawada");

        Customer c2 = new Customer(
            10, "Ravi Kumar", "ravi@gmail.com",
            "9999999999", "Vijayawada");

        Console.WriteLine("Customer 1: " + c1);
        Console.WriteLine("Customer 2: " + c2);

        Console.WriteLine("Record Equality: " + (c1 == c2));

        Customer updated = c1 with
        {
            Address = "Hyderabad"
        };

        Console.WriteLine("Original Address: " + c1.Address);
        Console.WriteLine("Updated Address: " + updated.Address);

        Console.WriteLine("\n===== LATE BINDING =====");

        Shipment[] sampleShipments =
        {
            new Shipment("S1", "A", "B", "City A", "City B", 2),

            new DomesticShipment(
                "S2", "A", "B", "City A", "City B", 2, 100, "AP"),

            new InternationalShipment(
                "S3", "A", "B", "City A", "City C", 2, "USA", 300, 500),

            new ExpressShipment(
                "S4", "A", "B", "City A", "City B", 2,
                100, "AP", "High", 24)
        };

        foreach (Shipment shipment in sampleShipments)
        {
            Console.WriteLine(
                shipment.GetType().Name +
                ": Rs. " + shipment.CalculateDeliveryCharge());
        }

        Console.WriteLine("\n===== DYNAMIC DEMONSTRATION =====");

        dynamic value = 100;

        object[] values =
        {
            123,
            "TRK100",
            new TrackingDetails(
                "TRK100", "Vijayawada", "In Transit", DateTime.Now),
            true
        };

        foreach (object item in values)
        {
            value = item;

            deliveryService.DisplayTrackingInformation(value);
        }

        try
        {
            Console.WriteLine(value.NonExistingMember);
        }
        catch (RuntimeBinderException)
        {
            Console.WriteLine(
                "Runtime binding error handled successfully.");
        }

        Console.WriteLine("\n===== EXCEPTION DEMONSTRATION =====");

        try
        {
            int a = 100;
            int b = 0;

            Console.WriteLine(a / b);
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("DivideByZeroException handled.");
        }

        try
        {
            Shipment? shipment = null;

            Console.WriteLine(shipment!.ShipmentId);
        }
        catch (NullReferenceException)
        {
            Console.WriteLine("NullReferenceException handled.");
        }

        try
        {
            int[] numbers = { 10, 20, 30 };

            Console.WriteLine(numbers[5]);
        }
        catch (IndexOutOfRangeException)
        {
            Console.WriteLine("IndexOutOfRangeException handled.");
        }

        try
        {
            File.ReadAllText("missing-report.txt");
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("FileNotFoundException handled.");
        }

        try
        {
            int number = int.Parse("999999999999999999999");
        }
        catch (OverflowException)
        {
            Console.WriteLine("OverflowException handled.");
        }

        try
        {
            int number = int.Parse("Hello");
        }
        catch (FormatException)
        {
            Console.WriteLine("FormatException handled.");
        }

        try
        {
            throw new InvalidWeightException(
                "Package weight must be greater than 0 and not exceed 50 kg.");
        }
        catch (InvalidWeightException ex)
        {
            Console.WriteLine("Custom Exception: " + ex.Message);
        }
        finally
        {
            Console.WriteLine("Exception testing completed.");
        }

        Console.WriteLine("\n===== METHOD OVERLOADING =====");

        Console.WriteLine(
            shipmentService.CalculateCharge(2));

        Console.WriteLine(
            shipmentService.CalculateCharge(2, 100));

        Console.WriteLine(
            shipmentService.CalculateCharge(2, 100, 100));
    }
}
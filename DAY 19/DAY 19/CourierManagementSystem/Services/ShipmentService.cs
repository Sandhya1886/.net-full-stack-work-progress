using CourierManagement.Models;
using CourierManagement.Exceptions;

namespace CourierManagement.Services;

public class ShipmentService
{
    private Shipment[] shipments = new Shipment[100];

    private int count = 0;
    private int nextId = 1001;

    public string GenerateShipmentId()
    {
        return "SH" + nextId++;
    }

    public void AddShipment(Shipment shipment)
    {
        if (count >= 20)
        {
            throw new DeliveryLimitExceededException(
                "Daily shipment booking limit exceeded.");
        }

        shipments[count] = shipment;
        count++;
    }

    public Shipment FindShipment(string id)
    {
        for (int i = 0; i < count; i++)
        {
            if (shipments[i].ShipmentId == id)
            {
                return shipments[i];
            }
        }

        throw new ShipmentNotFoundException(
            "Shipment not found. Please enter a valid shipment ID.");
    }

    public void DisplayAllShipments()
    {
        if (count == 0)
        {
            Console.WriteLine("No shipments available.");
            return;
        }

        for (int i = 0; i < count; i++)
        {
            Console.WriteLine("\n-------------------------");
            shipments[i].DisplayShipmentDetails();
        }
    }

    // Method overloading

    public decimal CalculateCharge(double weight)
    {
        return (decimal)weight * 50;
    }

    public decimal CalculateCharge(double weight, double distance)
    {
        return (decimal)weight * 50 + (decimal)distance * 2;
    }

    public decimal CalculateCharge(
        double weight,
        double distance,
        decimal insuranceCharge)
    {
        return CalculateCharge(weight, distance) + insuranceCharge;
    }

    // Tuple statistics

    public (int Total, int Delivered, int Pending, int Cancelled)
        GetShipmentStatistics()
    {
        int delivered = 0;
        int cancelled = 0;

        for (int i = 0; i < count; i++)
        {
            if (shipments[i].DeliveryStatus == "Delivered")
                delivered++;

            if (shipments[i].DeliveryStatus == "Cancelled")
                cancelled++;
        }

        int pending = count - delivered - cancelled;

        return (count, delivered, pending, cancelled);
    }
}
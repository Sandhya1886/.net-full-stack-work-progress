using CourierManagement.Interfaces;

namespace CourierManagement.Models;

public class InternationalShipment : Shipment,
    ITrackable, IInsurable, IDeliverable
{
    public string DestinationCountry { get; set; }
    public decimal CustomsCharge { get; set; }
    public decimal InternationalShippingCharge { get; set; }

    public InternationalShipment(
        string id,
        string sender,
        string receiver,
        string source,
        string destination,
        double weight,
        string country,
        decimal customs,
        decimal shipping)
        : base(id, sender, receiver, source, destination, weight)
    {
        DestinationCountry = country;
        CustomsCharge = customs;
        InternationalShippingCharge = shipping;
    }

    public override decimal CalculateDeliveryCharge()
    {
        return (decimal)Weight * 500
               + CustomsCharge
               + InternationalShippingCharge;
    }

    public override void DisplayShipmentDetails()
    {
        base.DisplayShipmentDetails();

        Console.WriteLine($"Destination Country: {DestinationCountry}");
        Console.WriteLine($"Customs Charge: Rs. {CustomsCharge}");
        Console.WriteLine($"International Shipping Charge: Rs. {InternationalShippingCharge}");
    }

    public void TrackShipment()
    {
        Console.WriteLine($"Tracking ID: {ShipmentId}");
        Console.WriteLine($"Current Status: {DeliveryStatus}");
    }

    public string GetCurrentLocation()
    {
        return DeliveryStatus == "Delivered" ? Destination : Source;
    }

    public decimal CalculateInsurance()
    {
        return (decimal)Weight * 10;
    }

    public void DisplayInsuranceDetails()
    {
        Console.WriteLine($"Insurance Charge: Rs. {CalculateInsurance()}");
    }

    public void DeliverShipment()
    {
        UpdateDeliveryStatus("Delivered");
    }

    public new void UpdateDeliveryStatus(string status)
    {
        base.UpdateDeliveryStatus(status);
    }
}
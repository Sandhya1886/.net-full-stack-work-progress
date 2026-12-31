namespace CourierManagement.Services;

public class DeliveryService
{
    public (decimal Subtotal, decimal GSTAmount, decimal FinalAmount)
        CalculateShipmentBill(
            decimal deliveryCharge,
            decimal insuranceCharge,
            decimal customsCharge)
    {
        if (deliveryCharge < 0 ||
            insuranceCharge < 0 ||
            customsCharge < 0)
        {
            throw new ArgumentException(
                "Charges cannot be negative.");
        }

        decimal subtotal =
            deliveryCharge + insuranceCharge + customsCharge;

        decimal gst = subtotal * 18 / 100;

        decimal finalAmount = subtotal + gst;

        return (subtotal, gst, finalAmount);
    }

    public void DisplayTrackingInformation(dynamic value)
    {
        Console.WriteLine($"Value: {value}");
        Console.WriteLine($"Runtime Type: {value?.GetType().Name}");
    }
}
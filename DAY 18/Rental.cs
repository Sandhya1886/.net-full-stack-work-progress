
namespace VehicleRentalSystem
{
    public class Rental
    {
        public int BookingId { get; set; }
        public Vehicle RentedVehicle { get; set; }
        public Customer RentedCustomer { get; set; }
        public int RentalDays { get; set; }

        public decimal BaseRentalAmount { get; set; }
        public decimal AdditionalCharges { get; set; }
        public decimal GSTAmount { get; set; }
        public decimal DiscountPercentage { get; set; }
        public decimal FinalRentalAmount { get; set; }

        public bool IsReturned { get; set; }

        public decimal TotalRentalAmount =>
            BaseRentalAmount;

        public decimal ComputedGSTAmount =>
            TotalRentalAmount * Vehicle.GST_RATE / 100;

        public Rental(int id, Vehicle vehicle,
            Customer customer, int days,
            decimal baseAmount, decimal extra,
            decimal gst, decimal discount, decimal finalAmount)
        {
            BookingId = id;
            RentedVehicle = vehicle;
            RentedCustomer = customer;
            RentalDays = days;

            BaseRentalAmount = baseAmount;
            AdditionalCharges = extra;
            GSTAmount = gst;
            DiscountPercentage = discount;
            FinalRentalAmount = finalAmount;

            IsReturned = false;
        }

        public void DisplayRental()
        {
            Console.WriteLine("\nBooking ID: " + BookingId);
            Console.WriteLine("Customer: " + RentedCustomer.CustomerName);
            Console.WriteLine("Vehicle: " + RentedVehicle.VehicleName);
            Console.WriteLine("Rental Days: " + RentalDays);
            Console.WriteLine("Base Amount: Rs. " + BaseRentalAmount);
            Console.WriteLine("Additional Charges: Rs. " + AdditionalCharges);
            Console.WriteLine("Discount: " + DiscountPercentage + "%");
            Console.WriteLine("GST: Rs. " + GSTAmount);
            Console.WriteLine("Final Amount: Rs. " + FinalRentalAmount);
            Console.WriteLine("Returned: " + IsReturned);
        }
    }
}

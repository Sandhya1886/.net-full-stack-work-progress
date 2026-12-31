
using System;

namespace VehicleRentalSystem
{
    public class Vehicle
    {
        protected int vehicleId;
        protected string vehicleName;
        protected string registrationNumber;
        protected decimal rentalPricePerDay;
        protected bool isAvailable;

        public static string companyName;
        public static int totalVehicles;
        public static int totalBookings;
        public static decimal totalRevenue;

        public const decimal GST_RATE = 18m;
        public const int MAX_RENTAL_DAYS = 30;

        public readonly DateTime registrationDate;

        public int VehicleId => vehicleId;

        public string VehicleName { get; set; }
        public string VehicleColor { get; set; }
        public string RegistrationNumber { get; init; }

        public decimal RentalPricePerDay
        {
            get { return rentalPricePerDay; }
            set
            {
                if (value > 0)
                    rentalPricePerDay = value;
                else
                    Console.WriteLine("Invalid rental price!");
            }
        }

        private string customerPin = "";

        public string CustomerPin
        {
            set
            {
                if (value.Length == 4 && value.All(char.IsDigit))
                    customerPin = value;
                else
                    Console.WriteLine("PIN must contain exactly 4 digits.");
            }
        }

        static Vehicle()
        {
            companyName = "Smart Wheels Rentals";
            totalVehicles = 0;
            totalBookings = 0;
            totalRevenue = 0;

            Console.WriteLine("Vehicle static constructor executed.");
        }

        public Vehicle() : this(0, "General Vehicle", 500m)
        {
            Console.WriteLine("Default constructor executed.");
        }

        public Vehicle(int vehicleId, string vehicleName)
            : this(vehicleId, vehicleName, 500m)
        {
            Console.WriteLine("Two parameter constructor executed.");
        }

        public Vehicle(int vehicleId, string vehicleName, decimal rentalPricePerDay)
        {
            this.vehicleId = vehicleId;
            this.vehicleName = vehicleName;
            this.RentalPricePerDay = rentalPricePerDay;

            this.isAvailable = true;
            this.registrationDate = DateTime.Now;

            VehicleName = vehicleName;
            VehicleColor = "Not Specified";
            RegistrationNumber = "Not Assigned";

            totalVehicles++;

            Console.WriteLine("Parameterized constructor executed.");
        }

        public Vehicle(Vehicle existingVehicle)
            : this(100 + totalVehicles + 1,
                   existingVehicle.VehicleName,
                   existingVehicle.RentalPricePerDay)
        {
            VehicleColor = existingVehicle.VehicleColor;
            RegistrationNumber = existingVehicle.RegistrationNumber + "-COPY";

            Console.WriteLine("Copy constructor executed.");
        }

        public virtual decimal CalculateRental(int days)
        {
            return RentalPricePerDay * days;
        }

        public virtual void DisplayVehicleDetails()
        {
            Console.WriteLine("\nVehicle ID          : " + VehicleId);
            Console.WriteLine("Vehicle Name        : " + VehicleName);
            Console.WriteLine("Registration Number : " + RegistrationNumber);
            Console.WriteLine("Rental Price/Day    : Rs. " + RentalPricePerDay);
            Console.WriteLine("Color               : " + VehicleColor);
            Console.WriteLine("Registration Date   : " + registrationDate);
            Console.WriteLine("Availability        : " +
                (isAvailable ? "Available" : "Rented"));
        }

        public void RentVehicle()
        {
            if (isAvailable)
            {
                isAvailable = false;
                Console.WriteLine("Vehicle rented successfully.");
            }
            else
            {
                Console.WriteLine("Vehicle is already rented.");
            }
        }

        public void ReturnVehicle()
        {
            isAvailable = true;
            Console.WriteLine("Vehicle returned successfully.");
        }

        public void UpdateRentalPrice(decimal price)
        {
            RentalPricePerDay = price;
        }

        public bool IsAvailable => isAvailable;

        public static void DisplayCompanyDetails()
        {
            Console.WriteLine("\nCompany Name: " + companyName);
            Console.WriteLine("GST Rate: " + GST_RATE + "%");
        }

        public static void DisplayStatistics()
        {
            Console.WriteLine("\nTotal Vehicles: " + totalVehicles);
            Console.WriteLine("Total Bookings: " + totalBookings);
            Console.WriteLine("Total Revenue: Rs. " + totalRevenue);
        }

        public static decimal CalculateGST(decimal amount)
        {
            return amount * GST_RATE / 100;
        }

        public static bool ValidateRentalDays(int days)
        {
            return days >= 1 && days <= MAX_RENTAL_DAYS;
        }

        public static void CalculateRentalBill(
            decimal price, int days,
            out decimal baseAmount,
            out decimal gstAmount,
            out decimal finalAmount)
        {
            baseAmount = price * days;
            gstAmount = CalculateGST(baseAmount);
            finalAmount = baseAmount + gstAmount;
        }

        public static void DisplayRentalPrice(in decimal price)
        {
            Console.WriteLine("Rental Price: Rs. " + price);
        }

        public static decimal CalculateTotalAdditionalCharges(
            params decimal[] charges)
        {
            decimal total = 0;

            foreach (decimal charge in charges)
                total += charge;

            return total;
        }

        public static void RegisterCustomer(
            string customerName,
            string email,
            string phoneNumber,
            int age,
            string city)
        {
            Console.WriteLine("\nCustomer Registered: " + customerName);
        }

        public static void BookVehicle(
            int vehicleId,
            string customerName,
            int rentalDays = 1,
            bool insuranceRequired = false,
            decimal discountPercentage = 0)
        {
            Console.WriteLine("\nBooking Information");
            Console.WriteLine("Vehicle ID: " + vehicleId);
            Console.WriteLine("Customer: " + customerName);
            Console.WriteLine("Days: " + rentalDays);
            Console.WriteLine("Insurance: " + insuranceRequired);
            Console.WriteLine("Discount: " + discountPercentage);
        }
    }
}

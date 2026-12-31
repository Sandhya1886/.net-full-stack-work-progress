
namespace VehicleRentalSystem
{
    public class Truck : Vehicle
    {
        public decimal LoadingCapacity { get; set; }
        public int NumberOfWheels { get; set; }
        public decimal MaximumLoad { get; set; }

        public Truck(int id, string name, decimal price,
            string regNo, decimal capacity, int wheels, decimal maxLoad)
            : base(id, name, price)
        {
            RegistrationNumber = regNo;
            LoadingCapacity = capacity;
            NumberOfWheels = wheels;
            MaximumLoad = maxLoad;
        }

        public override decimal CalculateRental(int days)
        {
            return base.CalculateRental(days) + 1000;
        }

        public override void DisplayVehicleDetails()
        {
            Console.WriteLine("\n========== TRUCK DETAILS ==========");

            base.DisplayVehicleDetails();

            Console.WriteLine("Vehicle Type: Truck");
            Console.WriteLine("Loading Capacity: " + LoadingCapacity);
            Console.WriteLine("Number of Wheels: " + NumberOfWheels);
            Console.WriteLine("Maximum Load: " + MaximumLoad);
        }
    }
}

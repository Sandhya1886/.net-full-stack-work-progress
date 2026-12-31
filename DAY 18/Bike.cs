
namespace VehicleRentalSystem
{
    public class Bike : Vehicle
    {
        public int EngineCapacity { get; set; }
        public bool HelmetAvailable { get; set; }
        public decimal Mileage { get; set; }

        public Bike(int id, string name, decimal price,
            string regNo, int engine, bool helmet, decimal mileage)
            : base(id, name, price)
        {
            RegistrationNumber = regNo;
            EngineCapacity = engine;
            HelmetAvailable = helmet;
            Mileage = mileage;
        }

        public override decimal CalculateRental(int days)
        {
            return base.CalculateRental(days) + 100;
        }

        public override void DisplayVehicleDetails()
        {
            Console.WriteLine("\n========== BIKE DETAILS ==========");

            base.DisplayVehicleDetails();

            Console.WriteLine("Vehicle Type: Bike");
            Console.WriteLine("Engine Capacity: " + EngineCapacity);
            Console.WriteLine("Helmet Available: " + HelmetAvailable);
            Console.WriteLine("Mileage: " + Mileage);
        }
    }
}


namespace VehicleRentalSystem
{
    public class Car : Vehicle
    {
        public int NumberOfSeats { get; set; }
        public string FuelType { get; set; }
        public bool IsACAvailable { get; set; }

        public Car(int id, string name, decimal price,
            string regNo, int seats, string fuel, bool ac)
            : base(id, name, price)
        {
            RegistrationNumber = regNo;
            NumberOfSeats = seats;
            FuelType = fuel;
            IsACAvailable = ac;
        }

        public override decimal CalculateRental(int days)
        {
            return base.CalculateRental(days) + 500;
        }

        public override void DisplayVehicleDetails()
        {
            Console.WriteLine("\n========== CAR DETAILS ==========");

            base.DisplayVehicleDetails();

            Console.WriteLine("Vehicle Type: Car");
            Console.WriteLine("Seats: " + NumberOfSeats);
            Console.WriteLine("Fuel Type: " + FuelType);
            Console.WriteLine("AC Available: " + IsACAvailable);
        }
    }
}

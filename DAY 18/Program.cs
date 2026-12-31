
using System;
using System.Linq;

namespace VehicleRentalSystem
{
    public class RentalConfiguration
    {
        public string Currency { get; private set; }

        private RentalConfiguration()
        {
            Currency = "INR";
        }

        public static RentalConfiguration CreateConfiguration()
        {
            return new RentalConfiguration();
        }
    }

    public class Program
    {
        static RentalService service = new RentalService();

        static void Main(string[] args)
        {
            AddSampleVehicles();

            bool running = true;

            while (running)
            {
                Console.WriteLine("\n========================================");
                Console.WriteLine("       VEHICLE RENTAL MANAGEMENT");
                Console.WriteLine("========================================");

                Console.WriteLine("1. Add Vehicle");
                Console.WriteLine("2. Display All Vehicles");
                Console.WriteLine("3. Display Available Vehicles");
                Console.WriteLine("4. Register Customer");
                Console.WriteLine("5. Search Vehicle");
                Console.WriteLine("6. Book Vehicle");
                Console.WriteLine("7. Return Vehicle");
                Console.WriteLine("8. Calculate Rental Bill");
                Console.WriteLine("9. Display Booking History");
                Console.WriteLine("10. Display Company Statistics");
                Console.WriteLine("11. Exit");

                Console.Write("\nEnter your choice: ");

                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    Console.WriteLine("Enter a valid number.");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        AddVehicle();
                        break;

                    case 2:
                        service.DisplayAllVehicles();
                        break;

                    case 3:
                        service.DisplayAvailableVehicles();
                        break;

                    case 4:
                        RegisterCustomer();
                        break;

                    case 5:
                        SearchVehicle();
                        break;

                    case 6:
                        BookVehicle();
                        break;

                    case 7:
                        ReturnVehicle();
                        break;

                    case 8:
                        CalculateBill();
                        break;

                    case 9:
                        service.DisplayBookingHistory();
                        break;

                    case 10:
                        Vehicle.DisplayStatistics();
                        break;

                    case 11:
                        running = false;
                        Console.WriteLine("Thank you!");
                        break;

                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
        }

        static void AddSampleVehicles()
        {
            service.AddVehicle(new Car(
                101, "Hyundai Creta", 1500,
                "AP39AB1234", 5, "Petrol", true));

            service.AddVehicle(new Car(
                102, "Tata Nexon", 1400,
                "AP39CD5678", 5, "Diesel", true));

            service.AddVehicle(new Bike(
                201, "Royal Enfield", 500,
                "AP39EF1234", 350, true, 35));

            service.AddVehicle(new Bike(
                202, "Honda Activa", 300,
                "AP39GH5678", 110, true, 45));

            service.AddVehicle(new Truck(
                301, "Tata Truck", 3000,
                "AP39JK1234", 10, 10, 12));

            service.AddVehicle(new Truck(
                302, "Ashok Leyland", 3500,
                "AP39LM5678", 12, 12, 15));
        }

        static void AddVehicle()
        {
            Console.WriteLine("\n1. Car");
            Console.WriteLine("2. Bike");
            Console.WriteLine("3. Truck");

            Console.Write("Select type: ");
            int.TryParse(Console.ReadLine(), out int type);

            Console.Write("Vehicle ID: ");
            int.TryParse(Console.ReadLine(), out int id);

            Console.Write("Vehicle Name: ");
            string name = Console.ReadLine() ?? "";

            Console.Write("Rental Price: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal price)
                || price <= 0)
            {
                Console.WriteLine("Invalid price.");
                return;
            }

            Console.Write("Registration Number: ");
            string reg = Console.ReadLine() ?? "";

            Vehicle vehicle = null;

            if (type == 1)
            {
                Console.Write("Number of Seats: ");
                int.TryParse(Console.ReadLine(), out int seats);

                Console.Write("Fuel Type: ");
                string fuel = Console.ReadLine() ?? "";

                Console.Write("AC Available (true/false): ");
                bool.TryParse(Console.ReadLine(), out bool ac);

                vehicle = new Car(
                    id, name, price, reg, seats, fuel, ac);
            }
            else if (type == 2)
            {
                Console.Write("Engine Capacity: ");
                int.TryParse(Console.ReadLine(), out int engine);

                Console.Write("Helmet Available (true/false): ");
                bool.TryParse(Console.ReadLine(), out bool helmet);

                Console.Write("Mileage: ");
                decimal.TryParse(Console.ReadLine(), out decimal mileage);

                vehicle = new Bike(
                    id, name, price, reg, engine, helmet, mileage);
            }
            else if (type == 3)
            {
                Console.Write("Loading Capacity: ");
                decimal.TryParse(Console.ReadLine(), out decimal capacity);

                Console.Write("Number of Wheels: ");
                int.TryParse(Console.ReadLine(), out int wheels);

                Console.Write("Maximum Load: ");
                decimal.TryParse(Console.ReadLine(), out decimal maxLoad);

                vehicle = new Truck(
                    id, name, price, reg, capacity, wheels, maxLoad);
            }

            if (vehicle != null)
            {
                service.AddVehicle(vehicle);
                Console.WriteLine("Vehicle added successfully.");
            }
            else
            {
                Console.WriteLine("Invalid vehicle type.");
            }
        }

        static void RegisterCustomer()
        {
            Console.Write("Customer Name: ");
            string name = Console.ReadLine() ?? "";

            Console.Write("Email: ");
            string email = Console.ReadLine() ?? "";

            Console.Write("Phone Number: ");
            string phone = Console.ReadLine() ?? "";

            Console.Write("Age: ");
            int.TryParse(Console.ReadLine(), out int age);

            Console.Write("City: ");
            string city = Console.ReadLine() ?? "";

            Customer customer = new Customer(
                name, email, phone, age, city);

            service.AddCustomer(customer);

            Console.WriteLine("Customer registered successfully.");

            // Named arguments in different order.
            Vehicle.RegisterCustomer(
                city: city,
                age: age,
                phoneNumber: phone,
                email: email,
                customerName: name);
        }

        static void SearchVehicle()
        {
            Console.WriteLine("1. Search by ID");
            Console.WriteLine("2. Search by Name");
            Console.WriteLine("3. Search by Maximum Price");

            int.TryParse(Console.ReadLine(), out int option);

            if (option == 1)
            {
                Console.Write("Enter ID: ");
                int.TryParse(Console.ReadLine(), out int id);
                service.SearchVehicle(id);
            }
            else if (option == 2)
            {
                Console.Write("Enter Name: ");
                service.SearchVehicle(Console.ReadLine() ?? "");
            }
            else if (option == 3)
            {
                Console.Write("Maximum Price: ");
                if (decimal.TryParse(Console.ReadLine(), out decimal price))
                    service.SearchVehicle(price);
                else
                    Console.WriteLine("Invalid price.");
            }
        }

        static void BookVehicle()
        {
            Console.Write("Vehicle ID: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid ID.");
                return;
            }

            Console.Write("Customer Name: ");
            string name = Console.ReadLine() ?? "";

            Console.Write("Rental Days: ");
            if (!int.TryParse(Console.ReadLine(), out int days))
            {
                Console.WriteLine("Invalid days.");
                return;
            }

            Console.Write("Insurance Required (true/false): ");
            bool.TryParse(Console.ReadLine(), out bool insurance);

            Console.Write("Discount Percentage: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal discount)
                || discount < 0 || discount > 100)
            {
                Console.WriteLine("Invalid discount.");
                return;
            }

            service.BookVehicle(
                id, name, days, insurance, discount);

            // Optional parameters demonstration.
            Vehicle.BookVehicle(id, name);

            Vehicle.BookVehicle(
                vehicleId: id,
                customerName: name,
                rentalDays: days,
                insuranceRequired: insurance,
                discountPercentage: discount);
        }

        static void ReturnVehicle()
        {
            Console.Write("Enter Vehicle ID: ");
            if (int.TryParse(Console.ReadLine(), out int id))
                service.ReturnVehicle(id);
            else
                Console.WriteLine("Invalid ID.");
        }

        static void CalculateBill()
        {
            Console.Write("Rental Price Per Day: ");

            if (!decimal.TryParse(Console.ReadLine(), out decimal price)
                || price <= 0)
            {
                Console.WriteLine("Invalid price.");
                return;
            }

            Console.Write("Rental Days: ");

            if (!int.TryParse(Console.ReadLine(), out int days)
                || !Vehicle.ValidateRentalDays(days))
            {
                Console.WriteLine("Invalid rental days.");
                return;
            }

            Vehicle.CalculateRentalBill(
                price, days,
                out decimal baseAmount,
                out decimal gst,
                out decimal finalAmount);

            Console.WriteLine("\nBase Amount: Rs. " + baseAmount);
            Console.WriteLine("GST Amount: Rs. " + gst);
            Console.WriteLine("Final Amount: Rs. " + finalAmount);

            Vehicle.DisplayRentalPrice(in price);

            Console.WriteLine("\nAdditional Charges:");

            Console.WriteLine(
                Vehicle.CalculateTotalAdditionalCharges());

            Console.WriteLine(
                Vehicle.CalculateTotalAdditionalCharges(100, 500));

            Console.WriteLine(
                Vehicle.CalculateTotalAdditionalCharges(100, 500, 200));

            Console.WriteLine(
                Vehicle.CalculateTotalAdditionalCharges(
                    100, 500, 200, 50, 150));
        }
    }
}

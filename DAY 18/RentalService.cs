
using System;
using System.Collections.Generic;
using System.Linq;

namespace VehicleRentalSystem
{
    public class RentalService
    {
        public List<Vehicle> vehicles = new List<Vehicle>();
        public List<Customer> customers = new List<Customer>();
        public List<Rental> rentals = new List<Rental>();

        private int nextBookingId = 1001;

        public void AddVehicle(Vehicle vehicle)
        {
            vehicles.Add(vehicle);
        }

        public void AddCustomer(Customer customer)
        {
            customers.Add(customer);
        }

        public Vehicle FindVehicle(int id)
        {
            return vehicles.FirstOrDefault(v => v.VehicleId == id);
        }

        // CalculateBill overloading

        public decimal CalculateBill(decimal price)
        {
            return price;
        }

        public decimal CalculateBill(decimal price, int days)
        {
            return price * days;
        }

        public decimal CalculateBill(
            decimal price, int days, decimal discount)
        {
            decimal amount = price * days;
            return amount - (amount * discount / 100);
        }

        // SearchVehicle overloading

        public void SearchVehicle(int id)
        {
            Vehicle vehicle = FindVehicle(id);

            if (vehicle != null)
                vehicle.DisplayVehicleDetails();
            else
                Console.WriteLine("Vehicle not found.");
        }

        public void SearchVehicle(string name)
        {
            foreach (Vehicle v in vehicles)
            {
                if (v.VehicleName.Contains(
                    name, StringComparison.OrdinalIgnoreCase))
                    v.DisplayVehicleDetails();
            }
        }

        public void SearchVehicle(decimal maximumPrice)
        {
            foreach (Vehicle v in vehicles)
            {
                if (v.RentalPricePerDay <= maximumPrice)
                    v.DisplayVehicleDetails();
            }
        }

        // Static method overloading

        public static void DisplayBooking(
            int bookingId, string customerName)
        {
            Console.WriteLine(bookingId + " " + customerName);
        }

        public static void DisplayBooking(
            string customerName, int bookingId)
        {
            Console.WriteLine(customerName + " " + bookingId);
        }

        public bool BookVehicle(int id, string name,
            int days, bool insurance, decimal discount)
        {
            Vehicle vehicle = FindVehicle(id);

            if (vehicle == null)
            {
                Console.WriteLine("Vehicle not found.");
                return false;
            }

            if (!vehicle.IsAvailable)
            {
                Console.WriteLine("Vehicle is not available.");
                return false;
            }

            if (!Vehicle.ValidateRentalDays(days))
            {
                Console.WriteLine("Invalid rental days.");
                return false;
            }

            Customer customer = customers.FirstOrDefault(
                c => c.CustomerName.Equals(
                    name, StringComparison.OrdinalIgnoreCase));

            if (customer == null)
            {
                Console.WriteLine("Register customer first.");
                return false;
            }

            decimal baseAmount = vehicle.CalculateRental(days);
            decimal extra = insurance ? 500m : 0m;

            decimal subtotal = baseAmount + extra;
            decimal discountAmount = subtotal * discount / 100;
            decimal taxable = subtotal - discountAmount;

            decimal gst = Vehicle.CalculateGST(taxable);
            decimal finalAmount = taxable + gst;

            Rental rental = new Rental(
                nextBookingId++, vehicle, customer,
                days, baseAmount, extra, gst,
                discount, finalAmount);

            rentals.Add(rental);

            vehicle.RentVehicle();

            Vehicle.totalBookings++;
            Vehicle.totalRevenue += finalAmount;

            Console.WriteLine("\n========== RENTAL INVOICE ==========");
            rental.DisplayRental();

            Console.WriteLine("\nVehicle Booked Successfully!");

            return true;
        }

        public void ReturnVehicle(int id)
        {
            Vehicle vehicle = FindVehicle(id);

            if (vehicle == null)
            {
                Console.WriteLine("Vehicle not found.");
                return;
            }

            Rental rental = rentals.LastOrDefault(
                r => r.RentedVehicle.VehicleId == id &&
                     !r.IsReturned);

            if (rental == null)
            {
                Console.WriteLine("No active booking found.");
                return;
            }

            vehicle.ReturnVehicle();
            rental.IsReturned = true;
        }

        public void DisplayAllVehicles()
        {
            foreach (Vehicle vehicle in vehicles)
                vehicle.DisplayVehicleDetails();
        }

        public void DisplayAvailableVehicles()
        {
            foreach (Vehicle vehicle in vehicles)
            {
                if (vehicle.IsAvailable)
                    vehicle.DisplayVehicleDetails();
            }
        }

        public void DisplayBookingHistory()
        {
            foreach (Rental rental in rentals)
                rental.DisplayRental();
        }
    }
}

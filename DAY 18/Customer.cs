
namespace VehicleRentalSystem
{
    public class Customer
    {
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public string PhoneNumber { get; set; }
        public int Age { get; set; }
        public string City { get; set; }

        public Customer(string name, string email,
            string phone, int age, string city)
        {
            CustomerName = name;
            CustomerEmail = email;
            PhoneNumber = phone;
            Age = age;
            City = city;
        }

        public void DisplayCustomer()
        {
            Console.WriteLine("Customer Name: " + CustomerName);
            Console.WriteLine("Email: " + CustomerEmail);
            Console.WriteLine("Phone: " + PhoneNumber);
        }
    }
}

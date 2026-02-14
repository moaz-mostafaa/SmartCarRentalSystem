using System.ComponentModel;
using System.Reflection.Metadata;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Channels;
using System.Threading.Tasks;
using System.Transactions;


class Car {

    public int Id;
    public string Brand;
    public String Model;
    public int Priceperday;
    public bool IsAvailable { get; set; } = true;

    public Car(int id, string brand, String model, int priceperday)
    {
        Id = id;
        Brand = brand;
        Model = model;
        Priceperday = priceperday;
    }
    
    
}
class Customer
{
    public int Id;
    public string Name;
    public String Phone;
    public String LicenseNumber;
}

class Rental
{
    public int Id { get; set; }

    public Car RentedCar { get; set; }

    public Customer Customer { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public decimal TotalPrice { get; set; }
} 
 
    class RentalSystem
    {
        public static List<Car> Cars = new List<Car>();
        public static List<Customer> Customers = new List<Customer>();
        public static List<Rental> Rentals = new List<Rental>();
    }

class Program
{
    static void Main(string[] args)
    {
        bool run = true;
        while (run) {

            Console.WriteLine("\n===== Car Rental System =====");
            Console.WriteLine("1. Add Car");
            Console.WriteLine("2. Show Cars");
            Console.WriteLine("3. Rent Car");
            Console.WriteLine("4. Return Car");
            Console.WriteLine("5. Exit");
            Console.Write("Choose: ");

            int number = int.Parse(Console.ReadLine());

            switch (number)
            {

                case 1:
                    Addcar();
                    break;

                case 2:
                    Showcars();
                    break;

                case 3:
                    RentCar();
                    break;

                case 4:
                    Return();
                    break;

                case 5:
                    run = false;
                    break;

            }
        }
    }

    static void Addcar()
    {

        Console.Write("Id: ");
        int id = int.Parse(Console.ReadLine());

        Console.Write("Brand: ");
        string brand = Console.ReadLine();

        Console.Write("Model: ");
        string model = Console.ReadLine();

        Console.Write("Price Per Day: ");
        int pricePerDay = int.Parse(Console.ReadLine());


        Car car = new Car(id, brand, model, pricePerDay);
        RentalSystem.Cars.Add(car);
    }

    static void AddCustomer()
    {
        Customer c = new Customer();

        Console.Write("Id: ");
        c.Id = int.Parse(Console.ReadLine());

        Console.Write("Name: ");
        c.Name = Console.ReadLine();

        Console.Write("Phone: ");
        c.Phone = Console.ReadLine();

        Console.Write("License: ");
        c.LicenseNumber = Console.ReadLine();

        RentalSystem.Customers.Add(c);

        Console.WriteLine("Customer Added ");
    }

    static void Showcars() {

        foreach (Car car in RentalSystem.Cars)
        {
            Console.WriteLine(car.Id);
            Console.WriteLine(car.Model);
            Console.WriteLine(car.Brand);
            Console.WriteLine(car.Priceperday);
        }
    }
    static void RentCar()
    {
        Console.WriteLine("Enter car id : ");
        int id = int.Parse(Console.ReadLine());
        bool f = false;

        foreach (Car car in RentalSystem.Cars)
        {
            if (car.Id == id && car.IsAvailable)
            {
                Console.WriteLine("the procss done ");
                car.IsAvailable = false;
                f = true;
                break;
            }
            
        }
         if (f == false)
         {
            Console.WriteLine("Car not available ");
         }
    }
    static void Return()
    {
        Console.WriteLine("entr  car  id : ");
        int id = int.Parse(Console.ReadLine());

        Car car = RentalSystem.Cars.Find(c => c.Id == id); {

            if (car != null)
            {
                car.IsAvailable = true;
                Console.WriteLine("Car Returned ");
            }
            else {

                Console.WriteLine("car not found ");
            }
        }
        
    }
}




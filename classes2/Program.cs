public class Program
{
    public static void Main()
    {
        Car car1 = new Car("Toyota", "Camry", 2020);
        Motorcycle m1 = new Motorcycle("Honda", "CBR500R", 2021);

        Console.WriteLine("--- Vehicle Information ---");
        Console.WriteLine($"Car: {car1}");
        car1.Park();

        Console.WriteLine($"Motorcycle: {m1}");
        m1.Wheelie();
    }
}








public class Vehicle
{
    public string Make { get; set; }
    public string Model { get; set; }
    public int Year { get; set; }
    public Vehicle(string make, string model, int year)
    {
        Make = make;
        Model = model;
        Year = year;
    }
    public override string ToString()
    {
        return $"{Year} {Make} {Model}";
    }
}


public class Car : Vehicle
{
    public Car(string make, string model, int year) : base(make, model, year)
    {
    }

    public void Park()
    {
        Console.WriteLine("This car is parked.");
    }
}
public class Motorcycle : Vehicle
{
    public Motorcycle(string make, string model, int year) : base(make, model, year)
    {
    }

    public void Wheelie()
    {
        Console.WriteLine("This motorcycle is doing a wheelie!");
    }
}

using System;
using System.Collections.Generic;
abstract class Vehicle
{
    public string Company { set; get; }
    public string Model { set; get; }
    public double DailyRentalRate { set; get; }

    public Vehicle(string company, string model, double dailyrate)
    {
        Company = company;
        Model = model;
        DailyRentalRate = dailyrate;
    }
    public abstract double CalculateCost(int days);

    public virtual void DisplayInfo(int days)
    {
        Console.WriteLine($"Vehicle : {Company} {Model}");
        Console.WriteLine($"Daily Rental Rate : ${DailyRentalRate:F2}");
        Console.WriteLine($"Total Rental cost for {days} day(s) : ${CalculateCost(days):F2}\n");
    }
}

class Car : Vehicle
{
    public Car(string company, string model, double dailyrate) : base(company, model, dailyrate) { }
    public override double CalculateCost(int days)
    {
        double cost = DailyRentalRate * days;
        if (days > 7)
        {
            cost *= 0.9;
        }
        return cost;
    }
}
class Bike : Vehicle
{
    public Bike(string company, string model, double dailyrate) : base(company, model, dailyrate) { }

    public override double CalculateCost(int days)
    {
        double cost = DailyRentalRate * days;
        if (days > 3)
        {
            cost *= 0.8;
        }
        return cost;
    }
}
class Truck : Vehicle
{
    public double LoadCapacity { get; set; }
    public Truck(string company, string model, double dailyrate, double loadcapacity) : base(company, model, dailyrate)
    {
        LoadCapacity = loadcapacity;
    }
    public override double CalculateCost(int days)
    {
        double baseCost = DailyRentalRate * days;
        double extraLoadCost = LoadCapacity * 50;
        return baseCost + extraLoadCost;
    }

    public override void DisplayInfo(int days)
    {
        Console.WriteLine($"Vehicle: {Company} {Model} (Truck)");
        Console.WriteLine($"Daily Rental Rate : ${DailyRentalRate:F2}");
        Console.WriteLine($"Total Rental cost for {days} day(s): ${CalculateCost(days):F2}\n");
    }
}
class Program
{
    static void Main()
    {
        List<Vehicle> vehicles = new List<Vehicle>
        {
            new Car("Toyota", "Corolla", 50),
            new Car("Honda", "Civic", 60),
            new Bike("Yamaha", "R15", 20),
            new Bike("Suzuki", "Gixxer", 25),
            new Truck("Volvo", "FH16", 400, 5),
            new Truck("Ford", "vovi", 45, 3),
        };
        int rentalDays = 8;

        foreach (Vehicle v in vehicles)
        {
            v.DisplayInfo(rentalDays);
        }
    }
}
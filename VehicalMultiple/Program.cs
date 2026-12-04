using System;

class Vehicle
{
    public string Company { get; set; }
    public string Model { get; set; }

    public void DisplayVehicle()
    {
        Console.WriteLine($"Vehicle : {Company} {Model}");
    }
}

class Car : Vehicle
{
    public int Doors { get; set; }

    public void DisplayCar()
    {
        Console.WriteLine($"Car: {Company} {Model}, Doors: {Doors}");
    }
}

class Bike : Vehicle
{
    public bool HasCarrier { get; set; }

    public void DisplayBike()
    {
        Console.WriteLine($"Bike: {Company} {Model}, Has Carrier: {HasCarrier}");
    }
}
class Program
{
    static void Main()
    {
        Car car = new Car { Company = "Honda", Model = "Civic", Doors = 4 };
        Bike bike = new Bike { Company = "Yamaha", Model = "R15", HasCarrier = false };

        car.DisplayVehicle();
        car.DisplayCar();

        bike.DisplayVehicle();
        bike.DisplayBike();


    }
}
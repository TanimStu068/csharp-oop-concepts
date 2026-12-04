using System;
class Vehicle
{
    public string Company { get; set; }
    public string Model { get; set; }

    public Vehicle(string company, string model)
    {
        Company = company;
        Model = model;
    }

    public void DisplayVehicle()
    {
        Console.WriteLine($"Vehicle : {Company} {Model}");
    }
}
class Car : Vehicle
{
    public int Doors { get; set; }

    public Car(string company, string model, int doors) : base(company, model)
    {
        Doors = doors;
    }
    public void DisplayCar()
    {
        Console.WriteLine($"Car : {Company} {Model}, Doors : {Doors}");
    }
}
class Program
{
    static void Main()
    {
        Car myCar = new Car("Toyota", "Corolla", 4);

        myCar.DisplayCar();
        myCar.DisplayVehicle();
    }
}
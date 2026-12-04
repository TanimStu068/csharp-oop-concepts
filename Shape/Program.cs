using System;

abstract class Shape
{
    public abstract double CalculateArea();

    public void DisplayArea()
    {
        Console.WriteLine($"Area: {CalculateArea():F2}");
    }
}
class Rectangle : Shape
{
    public double Hight { get; set; }
    public double Weight { get; set; }

    public Rectangle(double hight, double weight)
    {
        Hight = hight;
        Weight = weight;
    }

    public override double CalculateArea()
    {
        return Weight * Hight;
    }
}
class Circle : Shape
{
    public double Radius { get; set; }
    public Circle(double radius)
    {
        Radius = radius;
    }

    public override double CalculateArea()
    {
        return Math.PI * Radius * Radius;
    }
}
class Program
{
    static void Main()
    {
        Shape rectangle = new Rectangle(5, 10);
        Shape circle = new Circle(7);

        Console.WriteLine("Rectangle:");
        rectangle.DisplayArea();

        Console.WriteLine("\nCircle:");
        circle.DisplayArea();
    }
}
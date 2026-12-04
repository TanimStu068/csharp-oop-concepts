using System;

class Employee
{
    private string name;
    private double salary;

    public string Name
    {
        get
        {
            return name;
        }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                Console.WriteLine("Name cannot be empty");
            }
            else
            {
                name = value;
            }
        }
    }
    public double Salary
    {
        get
        {
            return salary;
        }
        set
        {
            if (value < 0)
            {
                Console.WriteLine("Salary cannot be negative");
            }
            else
            {
                salary = value;
            }
        }
    }

    public void Display()
    {
        Console.WriteLine($"Employee: {Name}, Salary: {Salary}");
    }
}

class Program
{
    static void Main()
    {
        Employee emp = new Employee();
        emp.Name = "Taleban";
        emp.Salary = 5000;

        emp.Display();

        emp.Name = "";
        emp.Salary = -1000;
    }
}
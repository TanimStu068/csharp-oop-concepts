using System;
namespace University
{
    class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }

        public Person(string name, int age)
        {
            Name = name;
            Age = age;
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Name: {Name}, Age: {Age}");
        }
    }

    class Student : Person
    {
        public string StudentID { get; set; }
        public string Major { get; set; }

        public Student(string name, int age, string studentID, string major) : base(name, age)
        {
            StudentID = studentID;
            Major = major;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"StudentID: {StudentID}, Major: {Major}\n");
        }
    }

    class Teacher : Person
    {
        public string EmployeeID { get; set; }
        public string Subject { get; set; }

        public Teacher(string name, int age, string employeeID, string subject) : base(name, age)
        {
            EmployeeID = employeeID;
            Subject = subject;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"EmployeeID: {EmployeeID}, Subject: {Subject}");
        }
    }

    class Admin : Person
    {
        public string Department { get; set; }
        public string Role { get; set; }

        public Admin(string name, int age, string department, string role) : base(name, age)
        {
            Department = department;
            Role = role;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Department: {Department}, Role: {Role}\n");
        }
    }
}

class Program
{
    static void Main()
    {
        University.Student student1 = new University.Student("Alice", 20, "S101", "Computer Science");
        University.Teacher teacher1 = new University.Teacher("Mr. Bob", 40, "T201", "Mathematics");
        University.Admin admin1 = new University.Admin("Mrs. Carol", 35, "Admissions", "Coordinator");

        student1.DisplayInfo();
        teacher1.DisplayInfo();
        admin1.DisplayInfo();
    }
}

# C# Object-Oriented Programming Projects

A collection of small C# console projects for practicing object-oriented programming (OOP) concepts and related fundamentals. Each project focuses on a particular example and can be run independently.

## Projects

| Project | What it demonstrates |
| --- | --- |
| [`AccessModifiers`](./AccessModifiers/) | A bank-account example covering `public`, `private`, `protected`, and `internal` access, plus inheritance. |
| [`BookManagement`](./BookManagement/) | Creating and displaying `Book` objects, constructors, properties, arrays, and basic console input validation. |
| [`encapsulation`](./encapsulation/) | Encapsulation with private employee fields and properties that validate names and salaries. |
| [`HospitalPatientRecordSystem`](./HospitalPatientRecordSystem/) | A simple patient, doctor, and appointment manager with validation, collections, searching, updating, and cancellation. |
| [`Printer`](./Printer/) | Demonstrates method hiding with the `new` keyword and how calls behave through base and derived references. |
| [`Shape`](./Shape/) | Abstract classes, abstract methods, overriding, and polymorphism with rectangle and circle area calculations. |
| [`Sum`](./Sum/) | C# `ref` and `out` parameters by swapping two values and returning their sum. |
| [`University`](./University/) | Inheritance and method overriding with `Person`, `Student`, `Teacher`, and `Admin`; also includes a small interface implementation example. |
| [`VehicalMultiple`](./VehicalMultiple/) | A `Vehicle` base class with `Car` and `Bike` subclasses, illustrating hierarchical inheritance. |
| [`vehicle_single`](./vehicle_single/) | Single inheritance, constructors, and base-constructor calls with `Vehicle` and `Car`. |
| [`tempApp`](./tempApp/) | A vehicle-rental example using an abstract base class, overridden pricing rules, virtual display behavior, and a collection of vehicles. |
| [`rental_rate_vehicle.cs`](./rental_rate_vehicle.cs) | A standalone source-file version of the vehicle-rental example in `tempApp`. |

## OOP concepts covered

- Classes, objects, fields, properties, and constructors
- Encapsulation and property-based validation
- Access modifiers
- Inheritance and base-constructor calls
- Abstract classes and abstract methods
- Method overriding and runtime polymorphism
- Method hiding with `new`
- Interfaces
- Object composition and collections

The examples also practice console input/output, arrays, `List<T>`, LINQ searches, and `ref`/`out` parameters.

## Requirements

- .NET 8 SDK

## Run a project

From this folder, run a project by specifying its `.csproj` file:

```bash
dotnet run --project Shape/Shape.csproj
```

Replace `Shape/Shape.csproj` with another project path from the table. The root `oop.sln` solution includes several of the projects and can be built with:

```bash
dotnet build oop.sln
```

`rental_rate_vehicle.cs` is a source file rather than a standalone project; run the `tempApp` project for the runnable vehicle-rental example.

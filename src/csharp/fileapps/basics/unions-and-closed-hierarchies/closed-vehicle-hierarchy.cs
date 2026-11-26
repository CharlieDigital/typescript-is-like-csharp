// Demonstrates: a C# 15 `closed` class hierarchy with shared behavior and exhaustive type switching
// Guide: docs/pages/basics/unions-and-closed-hierarchies.md#closed-hierarchies-closed
// Run:   dotnet run src/csharp/fileapps/basics/unions-and-closed-hierarchies/closed-vehicle-hierarchy.cs

Vehicle[] fleet = [new Car(5), new Suv(7), new Minivan(8)];

foreach (var vehicle in fleet) {
  Console.WriteLine($"{vehicle.Describe()} -> {Category(vehicle)}");
}
// Car with 5 seats -> Commuter
// Suv with 7 seats -> Family
// Minivan with 8 seats -> Family

// ❌ new Vehicle(5) would not compile: a `closed` base is implicitly abstract

string Category(Vehicle vehicle) => vehicle switch {
  Car => "Commuter",
  Suv or Minivan => "Family"
};

public closed class Vehicle(int seats) {
  public int Seats { get; } = seats;

  public string Describe() => $"{GetType().Name} with {Seats} seats";
}

public sealed class Car(int seats) : Vehicle(seats);

public sealed class Suv(int seats) : Vehicle(seats);

public sealed class Minivan(int seats) : Vehicle(seats);

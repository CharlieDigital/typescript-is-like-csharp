// Demonstrates: vehicle switch expressions
// Guide: docs/pages/bonus/switch-expression.md#vehicle-switch-expressions
// Run:   dotnet run src/csharp/fileapps/bonus/switch-expression/vehicle-switch-expressions.cs

var request = new {
  Vehicle = VehicleOption.Suv,
  PassengerCount = 5
};

Vehicle vehicle = request switch {
  { Vehicle: VehicleOption.Car } => new Car(),
  { Vehicle: VehicleOption.Suv } => new Suv(),
  { Vehicle: VehicleOption.Minivan } => new Minivan(),
  _ => throw new ArgumentException("Invalid vehicle option")
};

Vehicle vehicle2 = request.Vehicle switch {
  VehicleOption.Car => new Car(),
  VehicleOption.Suv => new Suv(),
  VehicleOption.Minivan => new Minivan(),
  _ => throw new ArgumentException("Invalid vehicle option")
};

var label = vehicle switch {
  Car => "Your car is arriving soon...",
  Suv => "Your SUV is arriving soon...",
  Minivan => "Your minivan is arriving soon...",
  _ => "Uh oh! We can't find your vehicle"
};

Vehicle vehicle3 = (Passengers: 5, Luggage: 6) switch {
  (> 6, > 8) => new Minivan(),
  (> 4, > 4) => new Suv(),
  _ => new Car()
}; // Suv

Console.WriteLine(vehicle3.GetType().Name);

enum VehicleOption { Car, Suv, Minivan }

abstract class Vehicle();
class Car : Vehicle { }
class Suv : Vehicle { }
class Minivan : Vehicle { }

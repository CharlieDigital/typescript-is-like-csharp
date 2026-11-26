// Demonstrates: C# 15 `union` declaration, implicit conversion, `is` patterns, and an exhaustive switch expression
// Guide: docs/pages/basics/unions-and-closed-hierarchies.md#type-unions-union
// Run:   dotnet run src/csharp/fileapps/basics/unions-and-closed-hierarchies/transit-union.cs

TransitOption ChooseTransit(int numPeople) =>
  numPeople switch {
    1 => new Scooter(true), // 👈 Implicit conversion from a case type
    < 5 => new Car(5),
    < 7 => new Car(8),
    _ => new Train(TrainType.Bullet)
  };

string Describe(TransitOption transit) => transit switch {
  Scooter s => $"Scooter (electric: {s.Electric})",
  Car c => $"Car with {c.Seats} seats",
  Train t => $"{t.Type} train",
  null => "Nothing selected" // 👈 Keeps the switch exhaustive without a `_` arm
};

var transit = ChooseTransit(7);
Console.WriteLine(Describe(transit)); // "Bullet train"
Console.WriteLine(Describe(ChooseTransit(6))); // "Car with 8 seats"
Console.WriteLine(Describe(ChooseTransit(1))); // "Scooter (electric: True)"

// Pattern checks look through the union to the case inside
var bigCar = ChooseTransit(6);
Console.WriteLine(bigCar is Car { Seats: 8 }); // True
Console.WriteLine(bigCar is Scooter); // False

// A defaulted union struct has no case inside, so it hits the `null` arm
Console.WriteLine(Describe(default)); // "Nothing selected"

enum TrainType { Bullet, Normal }

record Scooter(bool Electric);
record Car(int Seats);
record Train(TrainType Type);

public union TransitOption(Scooter, Car, Train);

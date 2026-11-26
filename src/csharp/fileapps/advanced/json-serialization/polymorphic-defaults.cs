// Demonstrates: polymorphic defaults
// Guide: docs/pages/advanced/json-serialization.md#polymorphic-defaults
// Run:   dotnet run src/csharp/fileapps/advanced/json-serialization/polymorphic-defaults.cs

#:property PublishAot=false

using System.Text.Json;
using System.Text.Json.Serialization;

var suv = new Suv();
var json = JsonSerializer.Serialize(suv);

Console.WriteLine(json);

var car = JsonSerializer.Deserialize<Car>(json);

Console.WriteLine(car);

abstract record Vehicle {
  public abstract int MaxSeats { get; init; }
}

record Car : Vehicle {
  public override int MaxSeats { get; init; } = 4;
}

record Suv : Vehicle {
  public override int MaxSeats { get; init; } = 6;
  public bool Has3rdRow => true;
}

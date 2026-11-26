// Demonstrates: disallow unmapped members
// Guide: docs/pages/advanced/json-serialization.md#disallow-unmapped-members
// Run:   dotnet run src/csharp/fileapps/advanced/json-serialization/disallow-unmapped-members.cs

#:property PublishAot=false

using System.Text.Json;
using System.Text.Json.Serialization;

var suv = new Suv();
var json = JsonSerializer.Serialize(suv);

Console.WriteLine(json);

try {
  var car = JsonSerializer.Deserialize<Car>(json);

  Console.WriteLine(car);
} catch (JsonException ex) {
  Console.WriteLine(ex.Message);
}

abstract record Vehicle {
  public abstract int MaxSeats { get; init; }
}

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
record Car : Vehicle {
  public override int MaxSeats { get; init; } = 4;
}

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
record Suv : Vehicle {
  public override int MaxSeats { get; init; } = 6;
  public bool Has3rdRow => true;
}

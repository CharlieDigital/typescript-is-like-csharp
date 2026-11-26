// Demonstrates: custom json options
// Guide: docs/pages/advanced/json-serialization.md#custom-json-options
// Run:   dotnet run src/csharp/fileapps/advanced/json-serialization/custom-json-options.cs

#:property PublishAot=false

using System.Text.Json;
using System.Text.Json.Serialization;

var driver = new Driver("Ada", VehicleType.Suv);
var json = JsonSerializer.Serialize(driver);

Console.WriteLine(json);

var options = new JsonSerializerOptions {
  Converters = { new JsonStringEnumConverter() },
  PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
};

json = JsonSerializer.Serialize(driver, options);

Console.WriteLine(json);

var namedDriver = new NamedDriver("Alan", VehicleType.Car);
json = JsonSerializer.Serialize(namedDriver, options);

Console.WriteLine(json);

var licensedDriver = new LicensedDriver("Charles", "12345", VehicleType.Minivan);
json = JsonSerializer.Serialize(licensedDriver, options);

Console.WriteLine(json);

public enum VehicleType { Car, Suv, Minivan }

public record Driver(
  string Name,
  VehicleType VehicleType
);

public record NamedDriver(
  [property: JsonPropertyName("driverName")]
  string Name,
  [property: JsonPropertyName("vehicleClass")]
  VehicleType VehicleType
);

public record LicensedDriver(
  string Name,
  [property: JsonIgnore]
  string LicenseNumber,
  VehicleType VehicleType
);

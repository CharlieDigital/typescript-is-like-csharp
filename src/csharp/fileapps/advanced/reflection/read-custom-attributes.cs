// Demonstrates: reading custom attributes on properties via System.Reflection to redact fields
// Guide: docs/pages/advanced/reflection.md#reading-custom-attributes
// Run:   dotnet run src/csharp/fileapps/advanced/reflection/read-custom-attributes.cs

using System.Reflection;

var driver = new Driver("Charles", "DL-12345", "Minivan");

foreach (var prop in typeof(Driver).GetProperties()) {
  var isSensitive = prop.GetCustomAttribute<SensitiveAttribute>() != null;
  var value = isSensitive ? "[REDACTED]" : prop.GetValue(driver);
  Console.WriteLine($"{prop.Name}: {value}");
}

// Name: Charles
// LicenseNumber: [REDACTED]
// Vehicle: Minivan

[AttributeUsage(AttributeTargets.Property)]
class SensitiveAttribute : Attribute;

record Driver(
  string Name,
  [property: Sensitive] string LicenseNumber,
  string Vehicle
);

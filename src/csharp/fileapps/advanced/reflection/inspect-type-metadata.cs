// Demonstrates: inspecting a type's properties and reading values with System.Reflection
// Guide: docs/pages/advanced/reflection.md#inspecting-types-and-properties
// Run:   dotnet run src/csharp/fileapps/advanced/reflection/inspect-type-metadata.cs

using System.Reflection;

var ada = new Contact("Ada", "Lovelace", 36);

// Inspect the type itself -- no instance required
Type type = typeof(Contact);
Console.WriteLine($"Type: {type.Name}");

foreach (PropertyInfo prop in type.GetProperties()) {
  var value = prop.GetValue(ada);
  Console.WriteLine($"{prop.Name} ({prop.PropertyType.Name}) = {value}");
}

// Type: Contact
// FirstName (String) = Ada
// LastName (String) = Lovelace
// Age (Int32) = 36

record Contact(string FirstName, string LastName, int Age);

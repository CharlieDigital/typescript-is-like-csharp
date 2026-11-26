// Demonstrates: looking up and invoking a method by name with System.Reflection
// Guide: docs/pages/advanced/reflection.md#invoking-methods-dynamically
// Run:   dotnet run src/csharp/fileapps/advanced/reflection/invoke-method-dynamically.cs

using System.Reflection;

var greeter = new Greeter();
MethodInfo? method = typeof(Greeter).GetMethod("Greet");

var result = method?.Invoke(greeter, ["Ada"]);
Console.WriteLine(result); // "Hello, Ada!"

class Greeter {
  public string Greet(string name) => $"Hello, {name}!";
}

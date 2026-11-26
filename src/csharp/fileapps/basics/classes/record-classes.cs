// Demonstrates: record classes
// Guide: docs/pages/basics/classes.md#record-classes
// Run:   dotnet run src/csharp/fileapps/basics/classes/record-classes.cs

var alan = new Contact("Alan", "Turing");
// alan.FirstName = "Alan"; // Error: cannot modify a record
alan = alan with { FirstName = "Al" }; // OK
var (FirstName, LastName) = alan; // Deconstructing a record
Console.WriteLine(alan.DisplayName); // "Al Turing"

var al = new Contact("Al", "Turing");
Console.WriteLine(al == alan);

record Contact(
  string FirstName,
  string LastName
) {
  public string DisplayName => $"{FirstName} {LastName}";
};

// Demonstrates: class deconstruct
// Guide: docs/pages/basics/destructuring-spread.md#class-deconstruct
// Run:   dotnet run src/csharp/fileapps/basics/destructuring-spread/class-deconstruct.cs

var ada = new Person {
  FirstName = "Ada",
  LastName = "Lovelace"
};

var (firstName, lastName) = ada;

Console.WriteLine(firstName); // Ada
Console.WriteLine(lastName); // Lovelace

public class Person {
  public string FirstName { get; set; }
  public string LastName { get; set; }
  // 👇 Manually added method
  public void Deconstruct(
    out string firstName,
    out string lastName
  ) {
    firstName = FirstName;
    lastName = LastName;
  }
}

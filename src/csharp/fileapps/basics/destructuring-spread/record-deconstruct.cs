// Demonstrates: record deconstruct
// Guide: docs/pages/basics/destructuring-spread.md#record-deconstruct
// Run:   dotnet run src/csharp/fileapps/basics/destructuring-spread/record-deconstruct.cs

var person = new Person("Ada", "Lovelace");

var (first, last) = person;

Console.WriteLine(first); // Ada
Console.WriteLine(last); // Lovelace

public record Person(string FirstName, string LastName);

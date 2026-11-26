// Demonstrates: a generic C# 15 union (`Option<T>`) used as a "maybe a value" return type
// Guide: docs/pages/basics/unions-and-closed-hierarchies.md#generic-unions
// Run:   dotnet run src/csharp/fileapps/basics/unions-and-closed-hierarchies/generic-option-union.cs

Option<Contact> FindContact(string firstName) => firstName == "Ada"
  ? new Some<Contact>(new Contact("Ada", "Lovelace"))
  : new None();

string Greet(Option<Contact> result) => result switch {
  Some<Contact> found => $"Hello, {found.Value.FirstName} {found.Value.LastName}",
  None => "Who?",
  null => "Who? (default)"
};

Console.WriteLine(Greet(FindContact("Ada"))); // "Hello, Ada Lovelace"
Console.WriteLine(Greet(FindContact("Alan"))); // "Who?"

record Contact(string FirstName, string LastName);

record None;
record Some<T>(T Value);

public union Option<T>(None, Some<T>);

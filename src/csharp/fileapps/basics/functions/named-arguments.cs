// Demonstrates: named arguments
// Guide: docs/pages/basics/functions.md#named-arguments
// Run:   dotnet run src/csharp/fileapps/basics/functions/named-arguments.cs

void fn(
  string? firstName,
  string? lastName
) {
  Console.WriteLine($"{firstName} {lastName}");
}

fn (lastName: "Lee", firstName: "Amy");

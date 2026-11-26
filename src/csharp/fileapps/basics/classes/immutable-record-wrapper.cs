// Demonstrates: immutable record wrapper
// Guide: docs/pages/basics/classes.md#immutable-record-wrapper
// Run:   dotnet run src/csharp/fileapps/basics/classes/immutable-record-wrapper.cs

var cost = new Cost(5); //  The value is immutable, but the reference is still mutable.

Console.WriteLine(cost);

record Cost(int Amount);

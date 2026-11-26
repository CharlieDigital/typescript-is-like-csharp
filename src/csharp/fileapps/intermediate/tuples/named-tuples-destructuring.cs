// Demonstrates: named tuples destructuring
// Guide: docs/pages/intermediate/tuples.md#named-tuples-destructuring
// Run:   dotnet run src/csharp/fileapps/intermediate/tuples/named-tuples-destructuring.cs

var ada = (Name: "Ada", Position: Position.Backend);
var alan = (Name: "Alan", Position: Position.Frontend);
var charles = (Name: "Charles", Position: Position.Infra);

Console.WriteLine(ada.Name);

var (candidateName, position) = alan;

Console.WriteLine(candidateName);

enum Position { Frontend, Backend, Database, Infra }

// Demonstrates: lambda expression
// Guide: docs/pages/basics/functions.md#lambda-expression
// Run:   dotnet run src/csharp/fileapps/basics/functions/lambda-expression.cs

var fn = (string msg) => Console.WriteLine(msg);

fn("Hello, World!");

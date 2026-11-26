// Demonstrates: params arguments
// Guide: docs/pages/basics/functions.md#params-arguments
// Run:   dotnet run src/csharp/fileapps/basics/functions/params-arguments.cs

void fn(params string[] args) {
  foreach (var arg in args) {
    Console.Write(arg);
  }
}

fn("a", "b", "c");

// Demonstrates: default parameters
// Guide: docs/pages/basics/functions.md#default-parameters
// Run:   dotnet run src/csharp/fileapps/basics/functions/default-parameters.cs

void fn(
  string name = "(no name)"
) {
  Console.WriteLine($"Hello, {name}");
}

fn();
fn("Carl");;

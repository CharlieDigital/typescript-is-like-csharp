// Demonstrates: local function
// Guide: docs/pages/basics/functions.md#local-function
// Run:   dotnet run src/csharp/fileapps/basics/functions/local-function.cs

void fn() {
  void fx() {
    Console.WriteLine("Hello, World!");
  }

  fx();
}

fn();

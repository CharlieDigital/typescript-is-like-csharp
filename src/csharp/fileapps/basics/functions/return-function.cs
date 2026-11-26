// Demonstrates: return function
// Guide: docs/pages/basics/functions.md#return-function
// Run:   dotnet run src/csharp/fileapps/basics/functions/return-function.cs

// Return a function
Action fn() {
  return () => {
    Console.WriteLine("Here");
  };
}

fn()();

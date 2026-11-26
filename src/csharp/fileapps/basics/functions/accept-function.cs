// Demonstrates: accept function
// Guide: docs/pages/basics/functions.md#accept-function
// Run:   dotnet run src/csharp/fileapps/basics/functions/accept-function.cs

// Accept a function
string fn(
  string name,
  Func<string, string> fx
) {
  return fx(name);
}

Console.WriteLine(
  fn("Steve", (name) => $"Hello, {name}")
); // Hello, Steve

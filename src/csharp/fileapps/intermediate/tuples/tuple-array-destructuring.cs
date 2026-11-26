// Demonstrates: tuple array destructuring
// Guide: docs/pages/intermediate/tuples.md#tuple-array-destructuring
// Run:   dotnet run src/csharp/fileapps/intermediate/tuples/tuple-array-destructuring.cs

(string, Position)[] GetCandidates() => new [] {
  ("Ada", Position.Backend),
  ("Alan", Position.Frontend),
  ("Charles", Position.Infra),
};

// Destructure 👇
foreach (var (name, position) in GetCandidates()) {
  Console.WriteLine($"{name}: {position}");
}

enum Position { Frontend, Backend, Database, Infra }

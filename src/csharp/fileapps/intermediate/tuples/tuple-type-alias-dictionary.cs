// Demonstrates: tuple type alias dictionary
// Guide: docs/pages/intermediate/tuples.md#tuple-type-alias-dictionary
// Run:   dotnet run src/csharp/fileapps/intermediate/tuples/tuple-type-alias-dictionary.cs

using Candidate = (
  int YoE,
  Position Position
);

var candidates = new Dictionary<string, Candidate> {
  ["Ada"] = (3, Position.Backend),
  ["Alan"] = (4, Position.Frontend),
  ["Charles"] = (5, Position.Infra),
};

void PrintCandidates(Dictionary<string, Candidate> currentCandidates) {
  // More tuples 👇
  foreach (var (key, value) in currentCandidates) {
    Console.WriteLine($"{key} has {value.YoE} years of experience and works on {value.Position}");
  }
}

PrintCandidates(candidates);

enum Position { Frontend, Backend, Database, Infra }

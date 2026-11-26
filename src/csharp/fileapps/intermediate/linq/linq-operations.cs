// Demonstrates: linq operations
// Guide: docs/pages/intermediate/linq.md#linq-operations
// Run:   dotnet run src/csharp/fileapps/intermediate/linq/linq-operations.cs

#:property PublishAot=false

var candidates = new List<Candidate> {
  new("Ada", Position.Backend, 5, ["C#", "Node.js", "Go"]),
  new("Alan", Position.Frontend, 3, ["React", "Vue", "C#", "MongoDB"]),
  new("Charles", Position.Database, 7, ["Postgres", "MongoDB"])
};

var backend = candidates.Where(c => c.Position == Position.Backend);

var names = candidates.Select(c => c.Name);

var log = (object payload) => Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(payload));

var techToCandidates = candidates.Aggregate(
  new Dictionary<string, List<string>>(),
  (map, c) => {
    foreach (var t in c.Tech) {
      if (!map.ContainsKey(t)) {
        map[t] = new();
      }

      map[t].Add(c.Name);
    }

    return map;
  }
);

log(techToCandidates);

var totalYoe = candidates.Sum(c => c.YoE);
log(totalYoe);

var totalYoe2 = candidates
  .Where(c => c.Name.StartsWith("A"))
  .Sum(c => c.YoE);
log(totalYoe2);

var minExp = candidates.MinBy(c => c.YoE);
log(minExp.Name);

var maxExp = candidates.MaxBy(c => c.YoE);
log(maxExp.Name);

var ada = candidates.FirstOrDefault(c => c.Name == "Ada");
log(ada);

enum Position { Frontend, Backend, Database, Infra }

record Candidate(
  string Name,
  Position Position,
  int YoE,
  string[] Tech
);

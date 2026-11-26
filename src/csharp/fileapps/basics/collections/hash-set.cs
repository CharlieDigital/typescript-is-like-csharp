// Demonstrates: hash set
// Guide: docs/pages/basics/collections.md#hash-set
// Run:   dotnet run src/csharp/fileapps/basics/collections/hash-set.cs

var uniqueIds = new HashSet<int>();
uniqueIds.Add(5);
uniqueIds.Add(1);
uniqueIds.Add(5);

foreach (var id in uniqueIds) {
  Console.WriteLine(id); // 5, 1
}

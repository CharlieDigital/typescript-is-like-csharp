// Demonstrates: dictionary
// Guide: docs/pages/basics/collections.md#dictionary
// Run:   dotnet run src/csharp/fileapps/basics/collections/dictionary.cs

var nameToAge = new Dictionary<string, int> {
  ["Anne"] = 12,
  ["Bert"] = 23,
  ["Carl"] = 43,
};

nameToAge.Add("Didi", 55);

// Enumerate
foreach (var entry in nameToAge.Values) {
  Console.WriteLine(entry); // Unordered
}

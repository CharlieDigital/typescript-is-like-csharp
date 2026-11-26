// Demonstrates: collection spread
// Guide: docs/pages/basics/destructuring-spread.md#collection-spread
// Run:   dotnet run src/csharp/fileapps/basics/destructuring-spread/collection-spread.cs

var mine = new [] { "apple", "banana" };
var yours = new [] { "orange", "grape" };

string[] ours = [.. mine, .. yours];
Console.WriteLine(string.Join(", ", ours)); // "apple, banana, orange, grape"

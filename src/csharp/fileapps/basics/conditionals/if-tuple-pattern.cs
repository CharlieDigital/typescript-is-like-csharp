// Demonstrates: if tuple pattern
// Guide: docs/pages/basics/conditionals.md#if-tuple-pattern
// Run:   dotnet run src/csharp/fileapps/basics/conditionals/if-tuple-pattern.cs

var account = ("Diamond Member", 100_000);

if (account is ("Diamond Member", >= 100_000)) {
  Console.WriteLine("You are a VIP!");
} else if (account is ("Gold Member", >= 50_000)) {
  Console.WriteLine("You are a Gold Member!");
} else if (account is ("Silver Member", >= 10_000)) {
  Console.WriteLine("You are a Silver Member!");
} else {
  Console.WriteLine("You are a regular member.");
}

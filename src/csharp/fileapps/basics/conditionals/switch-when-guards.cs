// Demonstrates: switch when guards
// Guide: docs/pages/basics/conditionals.md#switch-when-guards
// Run:   dotnet run src/csharp/fileapps/basics/conditionals/switch-when-guards.cs

var x = 99;

switch (x) {
  case <= 100 when x > 98:
    Console.WriteLine("You got an A+!");
    break;
  case <= 98 when x >= 90:
    Console.WriteLine("You got an A!");
    break;
  default:
    Console.WriteLine("You passed!");
    break;
}

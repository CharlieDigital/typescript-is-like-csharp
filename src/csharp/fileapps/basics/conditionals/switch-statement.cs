// Demonstrates: switch statement
// Guide: docs/pages/basics/conditionals.md#switch-statement
// Run:   dotnet run src/csharp/fileapps/basics/conditionals/switch-statement.cs

var x = 5;

switch (x) {
  case 0:
    Console.WriteLine("You win a dollar!");
    break;
  case 5:
    Console.WriteLine("You win a car!");
    break;
  default:
    Console.WriteLine("Play again!");
    break;
}

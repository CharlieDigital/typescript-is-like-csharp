// Demonstrates: switch tuple pattern
// Guide: docs/pages/basics/conditionals.md#switch-tuple-pattern
// Run:   dotnet run src/csharp/fileapps/basics/conditionals/switch-tuple-pattern.cs

var coursework = 95;
var midterm = 91;
var finals = 92;

switch ( (coursework, midterm, finals) ) {
  case (> 80, > 90, > 95):
  case (> 90, > 90, > 90):
    Console.WriteLine("You got an A!");
    break;
  case (> 80, > 80, > 80):
    Console.WriteLine("You got an B!");
    break;
  default:
    Console.WriteLine("You passed!");
    break;
}

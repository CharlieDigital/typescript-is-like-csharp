// Demonstrates: switch expression grade
// Guide: docs/pages/basics/conditionals.md#switch-expression-grade
// Run:   dotnet run src/csharp/fileapps/basics/conditionals/switch-expression-grade.cs

var courseGrade = (87, 91, 98) switch {
  ( > 90, > 90, > 95) => "A+",
  ( > 80, > 90, > 90) => "A",
  ( > 80, > 80, > 80) => "B",
  _ => "C"
};

Console.WriteLine(courseGrade);

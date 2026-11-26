// Demonstrates: primary constructor
// Guide: docs/pages/basics/classes.md#primary-constructor
// Run:   dotnet run src/csharp/fileapps/basics/classes/primary-constructor.cs

var frankie = new Person("Frank", "Sinatra");
frankie.Notify();

class Person(
  string firstName,
  string lastName
) {
  public string DisplayName => $"{firstName} {lastName}";

  public void Notify() {
    Console.WriteLine($"Notified {nameof(Person)}: {DisplayName}");
  }
}

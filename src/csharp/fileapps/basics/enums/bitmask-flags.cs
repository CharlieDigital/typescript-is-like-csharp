// Demonstrates: bitmask flags
// Guide: docs/pages/basics/enums.md#bitmask-flags
// Run:   dotnet run src/csharp/fileapps/basics/enums/bitmask-flags.cs

var status = Status.Processing;

Console.WriteLine(status);

var completedSuccessfully = Status.Completed | Status.Success;

if ((completedSuccessfully & Status.Success) == Status.Success) {
  Console.WriteLine("Completed successfully");
}

var completedWithError = Status.Completed | Status.Error;

if ((completedWithError & Status.Error) == Status.Error) {
  Console.WriteLine("Completed with error");
}

enum Status {
  Default = 0,
  Queued = 1,
  Processing = 2,
  Completed = 4,
  Success = 8,
  Error = 16
}

// Demonstrates: enum json serialization
// Guide: docs/pages/basics/enums.md#enum-json-serialization
// Run:   dotnet run src/csharp/fileapps/basics/enums/enum-json-serialization.cs

#:property PublishAot=false

using System.Text.Json;
using System.Text.Json.Serialization;

var options = new JsonSerializerOptions {
  Converters = { new JsonStringEnumConverter() }
};

var job1 = new Job("job1", Status.Completed);

Console.WriteLine(JsonSerializer.Serialize(job1));

Console.WriteLine(JsonSerializer.Serialize(job1, options));

enum Status {
  Default = 0,
  Queued = 1,
  Processing = 2,
  Completed = 4,
  Success = 8,
  Error = 16
}

record Job(string Name, Status Status);

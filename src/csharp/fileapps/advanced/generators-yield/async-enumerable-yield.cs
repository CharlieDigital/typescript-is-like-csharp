// Demonstrates: async enumerable yield
// Guide: docs/pages/advanced/generators-yield.md#async-enumerable-yield
// Run:   dotnet run src/csharp/fileapps/advanced/generators-yield/async-enumerable-yield.cs

var GetGcalEvents = async () => await Task.FromResult<string[]>([
  "gcal-1", "gcal-2"
]);

var GetO365Events = async () => await Task.FromResult<string[]>([
  "o365-1", "o365-2"
]);

async IAsyncEnumerable<string> GetEvents() {
  var gcalEvents = await GetGcalEvents();
  foreach (var evt in gcalEvents) {
    yield return evt;
  }

  var o365Events = await GetO365Events();
  foreach (var evt in o365Events) {
    yield return evt;
  }
}

await foreach (var evt in GetEvents()) {
  Console.WriteLine(evt);
}

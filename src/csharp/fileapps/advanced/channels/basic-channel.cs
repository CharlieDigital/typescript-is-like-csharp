// Demonstrates: bounded producer-consumer Channel<T> with backpressure and ReadAllAsync
// Guide: docs/pages/advanced/channels.md#basics-producer-and-consumer
// Run:   dotnet run src/csharp/fileapps/advanced/channels/basic-channel.cs

using System.Threading.Channels;

// Bounded capacity of 2 applies backpressure when full
var channel = Channel.CreateBounded<string>(2);

async Task ProduceAsync() {
  string[] jobs = ["resize-1", "resize-2", "resize-3"];
  foreach (var job in jobs) {
    await channel.Writer.WriteAsync(job);
    Console.WriteLine($"Queued: {job}");
  }
  channel.Writer.Complete();
}

async Task ConsumeAsync() {
  await foreach (var job in channel.Reader.ReadAllAsync()) {
    await Task.Delay(50);
    Console.WriteLine($"Processed: {job}");
  }
}

await Task.WhenAll(ProduceAsync(), ConsumeAsync());

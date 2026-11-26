// Demonstrates: fanning concurrent producers into one Channel<(int, Union)> with a C# 15 union
// Guide: docs/pages/advanced/channels.md#pairing-channels-with-c-15-unions
// Run:   dotnet run src/csharp/fileapps/advanced/channels/union-channel-fan-in.cs

using System.Threading.Channels;

var channel = Channel.CreateUnbounded<(int CallId, CallLogFacet Facet)>();

// Single reader aggregates results safely without locks
async Task ConsumeAsync() {
  var results = new Dictionary<int, List<string>>();

  await foreach (var (callId, facet) in channel.Reader.ReadAllAsync()) {
    var summary = facet switch {
      Urgency u => $"urgency={u.Level}",
      Routing r => $"team={r.Team}",
      Keywords k => $"tags=[{string.Join(", ", k.Tags)}]",
      null => "empty"
    };

    if (!results.TryGetValue(callId, out var list)) {
      list = [];
      results[callId] = list;
    }
    list.Add(summary);
  }

  foreach (var (callId, facets) in results) {
    Console.WriteLine($"Call #{callId}: {string.Join(" | ", facets)}");
  }
}

var consumer = ConsumeAsync(); // Start reading without awaiting

// Fan out independent facets for each call concurrently
var producers = new[] { 101, 102 }.SelectMany(callId => new[] {
  ProduceAsync(channel.Writer, callId, new Urgency("High")),
  ProduceAsync(channel.Writer, callId, new Routing("Billing")),
  ProduceAsync(channel.Writer, callId, new Keywords(["refund", "vip"]))
});

await Task.WhenAll(producers);
channel.Writer.Complete();
await consumer;

async Task ProduceAsync(
  ChannelWriter<(int, CallLogFacet)> writer,
  int callId,
  CallLogFacet facet
) {
  await Task.Delay(20); // Stand-in for an API or LLM call
  await writer.WriteAsync((callId, facet));
}

record Urgency(string Level);
record Routing(string Team);
record Keywords(string[] Tags);

public union CallLogFacet(Urgency, Routing, Keywords);

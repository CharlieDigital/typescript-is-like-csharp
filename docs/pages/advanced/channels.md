# Channels

[`System.Threading.Channels`](https://learn.microsoft.com/en-us/dotnet/core/extensions/channels) is .NET's built-in, thread-safe producer-consumer pipe (if you've used Go channels, you'll feel right at home).  One or more producers push items into the `Writer` side, one or more consumers pull them from the `Reader` side with `await foreach`, and the channel handles all the thread synchronization and backpressure for you.

TypeScript and Node.js don't ship a `Channel` type by name, so what's the closest built-in equivalent?  The Web Streams API's [`TransformStream`](https://developer.mozilla.org/en-US/docs/Web/API/TransformStream) (built into Node.js without any npm packages).  It gives you a `writable` writer, a `readable` async-iterable reader, and bounded backpressure via `highWaterMark`.

::: info Other JS/TS options
If you're in a Node-heavy codebase, `PassThrough({ objectMode: true })` from `node:stream` fills a similar role, and teams already using Nest.js sometimes reach for an RxJS `Subject`.  `TransformStream` is the cleanest zero-dependency parallel to `Channel<T>` because it supports async `write()` backpressure and `for await` out of the box.
:::

## Basics: Producer and Consumer

Here is a bounded queue with a capacity of `2`.  Once two items are buffered, the producer pauses until the consumer drains one:

<CodeSplitter>
  <template #left>

```ts{2-4,11,14,19,25}
// 1. Create a bounded pipe (capacity 2)
const channel = new TransformStream<
  string, string
>({}, { highWaterMark: 2 });
const writer = channel.writable.getWriter();

// 2. Producer: push jobs, then close
async function produce() {
  const jobs = ["job-1", "job-2", "job-3"];
  for (const job of jobs) {
    await writer.write(job);
    console.log(`Queued: ${job}`);
  }
  await writer.close();
}

// 3. Consumer: drain until closed
async function consume() {
  for await (const job of channel.readable) {
    console.log(`Processed: ${job}`);
  }
}

// 4. Run both concurrently
await Promise.all([produce(), consume()]);
```

  </template>
  <template #right>

```csharp{4,10,13,18,24}
using System.Threading.Channels;

// 1. Create a bounded channel (capacity 2)
var channel = Channel.CreateBounded<string>(2);

// 2. Producer: write jobs, then signal done
async Task ProduceAsync() {
  string[] jobs = ["job-1", "job-2", "job-3"];
  foreach (var job in jobs) {
    await channel.Writer.WriteAsync(job);
    Console.WriteLine($"Queued: {job}");
  }
  channel.Writer.Complete();
}

// 3. Consumer: drain until Complete() is called
async Task ConsumeAsync() {
  await foreach (var job in channel.Reader.ReadAllAsync()) {
    Console.WriteLine($"Processed: {job}");
  }
}

// 4. Run both concurrently
await Task.WhenAll(ProduceAsync(), ConsumeAsync());
```

  </template>
</CodeSplitter>

Notice how close the mental model is:

|Concept|TypeScript (`TransformStream`)|C# (`System.Threading.Channels`)|
|--|--|--|
|**Bounded queue**|`new TransformStream({}, { highWaterMark: 2 })`|`Channel.CreateBounded<T>(2)`|
|**Unbounded queue**|`new TransformStream()`| `Channel.CreateUnbounded<T>()`|
|**Push item**|`await writer.write(item)`|`await channel.Writer.WriteAsync(item)`|
|**Signal done**|`await writer.close()`|`channel.Writer.Complete()`|
|**Consume stream**|`for await (const x of stream.readable)`|`await foreach (var x in channel.Reader.ReadAllAsync())`|

::: warning Concurrent vs parallel
In Node.js, `TransformStream` runs concurrently on the single-threaded event loop.  In C#, `Channel<T>` is both concurrent ***and*** parallel -- multiple producers can write from different threads at the same time while a single reader drains them safely with zero manual locks.
:::

## Pairing Channels with C# 15 Unions

One of my favorite backend patterns is pairing channels with [unions](../basics/unions-and-closed-hierarchies.md).

Say you're processing incoming call logs and need to run three independent, slow tasks for each call (for example, three parallel LLM or API calls): score **urgency**, pick a **routing** team, and extract **keywords**.  Running those serially wastes time; running them in parallel and mutating shared state invites race conditions.

With a channel + union, all three producers run concurrently and push different result types into ***one*** typed stream, while a single consumer aggregates them without any locks:

<CodeSplitter>
  <template #left>

```ts{5,8-10,15,17-24,36}
// 1. Tagged union of independent facets
type Urgency = { kind: "urgency"; level: string };
type Routing = { kind: "routing"; team: string };
type Keywords = { kind: "keywords"; tags: string[] };
type CallFacet = Urgency | Routing | Keywords;

// 2. Single stream carrying (callId, facet)
const ch = new TransformStream<
  [number, CallFacet], [number, CallFacet]
>();
const writer = ch.writable.getWriter();

// 3. Single consumer switches on `kind`
async function consume() {
  for await (const [id, facet] of ch.readable) {
    let summary: string;
    switch (facet.kind) {
      case "urgency":
        summary = `urgency=${facet.level}`; break;
      case "routing":
        summary = `team=${facet.team}`; break;
      case "keywords":
        summary = `tags=${facet.tags.join(",")}`; break;
    }
    console.log(`Call #${id}: ${summary}`);
  }
}

// 4. Start consumer, fan out writes, then close
const consumer = consume();
await Promise.all([
  writer.write([101, { kind: "urgency", level: "High" }]),
  writer.write([101, { kind: "routing", team: "Billing" }]),
  writer.write([101, { kind: "keywords", tags: ["vip"] }])
]);
await writer.close();
await consumer;
```

  </template>
  <template #right>

```csharp{7,10-12,16-22,34}
using System.Threading.Channels;

// 1. Native C# 15 union (no `kind` tags needed)
record Urgency(string Level);
record Routing(string Team);
record Keywords(string[] Tags);
public union CallFacet(Urgency, Routing, Keywords);

// 2. Single channel carrying (Id, Facet)
var ch = Channel.CreateUnbounded<
  (int Id, CallFacet Facet)
>();

// 3. Single consumer with exhaustive switch
async Task ConsumeAsync() {
  await foreach (var (id, facet) in ch.Reader.ReadAllAsync()) {
    var summary = facet switch {
      Urgency u => $"urgency={u.Level}",
      Routing r => $"team={r.Team}",
      Keywords k => $"tags={string.Join(",", k.Tags)}",
      null => "empty"
    };
    Console.WriteLine($"Call #{id}: {summary}");
  }
}

// 4. Start consumer, fan out writes, then complete
var consumer = ConsumeAsync();
await Task.WhenAll(
  ch.Writer.WriteAsync((101, new Urgency("High"))).AsTask(),
  ch.Writer.WriteAsync((101, new Routing("Billing"))).AsTask(),
  ch.Writer.WriteAsync((101, new Keywords(["vip"]))).AsTask()
);
ch.Writer.Complete();
await consumer;
```

  </template>
</CodeSplitter>

Notice what this buys you on the C# side:

- **No locks on the aggregator**: Even if dozens of producer tasks finish on different threads at the same millisecond, the single `ReadAllAsync()` loop owns the aggregation state (a plain `Dictionary<int, ...>` -- no `ConcurrentDictionary` needed).
- **Compiler-checked fan-in**: Because `CallFacet` is a C# 15 `union`, adding a fourth facet (say, `Sentiment`) triggers a compiler warning (`CS8509`) on the reader's `switch` until you handle it.
- **No `kind` tags**: Each record converts implicitly to `CallFacet` and keeps its type metadata at runtime.

::: tip Great for streaming SSE and LLM pipelines too
Because `channel.Reader.ReadAllAsync()` returns an `IAsyncEnumerable<T>`, it plugs right into ASP.NET Core Server-Sent Events (SSE) and [Generators and Yield](./generators-yield.md) -- multiple upstream tasks can write tokens or events into one channel while your HTTP endpoint streams them straight out to the client.
:::

## Run the Examples

Both examples on this page are runnable `.NET 11` file-based apps in the repo:

|File|What it shows|
|--|--|
|[`basic-channel.cs`](https://github.com/CharlieDigital/typescript-is-like-csharp/blob/main/src/csharp/fileapps/advanced/channels/basic-channel.cs)|Bounded `Channel.CreateBounded<string>(2)` producer-consumer|
|[`union-channel-fan-in.cs`](https://github.com/CharlieDigital/typescript-is-like-csharp/blob/main/src/csharp/fileapps/advanced/channels/union-channel-fan-in.cs)|Concurrent call-log facet fan-in using a C# 15 `union` + single-reader aggregator|

```shell
dotnet run src/csharp/fileapps/advanced/channels/union-channel-fan-in.cs
```

## Further Reading

- [Official `System.Threading.Channels` docs](https://learn.microsoft.com/en-us/dotnet/core/extensions/channels)
- [C# Discriminated Unions and .NET Channels](https://chrlschn.dev/blog/2024/07/csharp-discriminated-unions-and-dotnet-channels/) (written with `OneOf` before C# 15 native unions landed -- same pattern, less boilerplate now!)
- [.NET Task Parallel Library vs `System.Threading.Channels`](https://chrlschn.dev/blog/2023/10/dotnet-task-parallel-library-vs-system-threading-channels/)
- [LLMs with .NET SSE + Channels](https://chrlschn.dev/blog/2024/05/need-for-speed-llms-beyond-openai-w-dotnet-sse-channels-llama3-fireworks-ai/)

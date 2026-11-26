# Reflection

In JavaScript, an object is a bag of keys at runtime (`Object.keys`, `typeof`, `instanceof`), and TypeScript's type annotations disappear when you compile.  That's why backend libraries like Nest.js and `class-validator` lean on `reflect-metadata` and decorators just to tell the runtime what type a property is supposed to be.

In C#, the compiler bakes full type metadata straight into the compiled assembly -- types, properties, parameter types, generics, attributes, and visibility.  [`System.Reflection`](https://learn.microsoft.com/en-us/dotnet/fundamentals/reflection/overview) lets you read that metadata at runtime, which is how .NET's DI container, EF Core, ASP.NET Core routing, and `System.Text.Json` work without making you write a second schema by hand.

## Inspecting Types and Properties

Notice the difference right away: in JavaScript, you can only inspect a live *instance*, and `typeof` only knows primitive buckets (`"string"`, `"number"`, `"object"`).  In C#, `typeof(Contact)` inspects the *type itself* even with zero instances in memory:

<CodeSplitter>
  <template #left>

```ts{14-15}
type Contact = {
  firstName: string;
  lastName: string;
  age: number;
};

const ada: Contact = {
  firstName: "Ada",
  lastName: "Lovelace",
  age: 36
};

// Need an instance; `Contact` is gone at runtime
for (const [key, val] of Object.entries(ada)) {
  console.log(`${key} (${typeof val}) = ${val}`);
}

// firstName (string) = Ada
// lastName (string) = Lovelace
// age (number) = 36
```

  </template>
  <template #right>

```csharp{12-13,15}
using System.Reflection;

record Contact(
  string FirstName,
  string LastName,
  int Age
);

var ada = new Contact("Ada", "Lovelace", 36);

// Inspect the type itself -- no instance needed
foreach (var prop in typeof(Contact).GetProperties()) {
  var val = prop.GetValue(ada);
  Console.WriteLine(
    $"{prop.Name} ({prop.PropertyType.Name}) = {val}"
  );
}

// FirstName (String) = Ada
// LastName (String) = Lovelace
// Age (Int32) = 36
```

  </template>
</CodeSplitter>

In TypeScript, if `age` were optional and omitted on `ada`, `Object.entries(ada)` wouldn't even know the `age` field exists on `Contact`.  In C#, `typeof(Contact).GetProperties()` always returns the full shape, complete with exact CLR types (`Int32`, `Decimal`, `DateOnly`, generic arguments, and nullability info).

## Reading Custom Attributes

Where reflection gets genuinely useful on a backend is pairing it with custom attributes (say, redacting sensitive fields in logs, mapping database columns, or registering API routes).

In TypeScript, getting custom metadata onto a property requires `experimentalDecorators` plus `reflect-metadata`.  In C#, attributes are baked into the compiled assembly and `GetCustomAttribute<T>()` reads them straight off the `PropertyInfo`:

<CodeSplitter>
  <template #left>

```ts{6,11-12,25}
import "reflect-metadata";

const SENSITIVE = Symbol("sensitive");

function Sensitive(target: object, key: string) {
  Reflect.defineMetadata(SENSITIVE, true, target, key);
}

class Driver {
  name: string;
  @Sensitive
  licenseNumber: string;
  vehicle: string;

  constructor(n: string, l: string, v: string) {
    this.name = n;
    this.licenseNumber = l;
    this.vehicle = v;
  }
}

const d = new Driver("Charles", "DL-12345", "Minivan");

for (const key of Object.keys(d)) {
  const hidden = Reflect.getMetadata(SENSITIVE, d, key);
  const val = hidden ? "[REDACTED]" : (d as any)[key];
  console.log(`${key}: ${val}`);
}
```

  </template>
  <template #right>

```csharp{3-4,8,15-16}
using System.Reflection;

[AttributeUsage(AttributeTargets.Property)]
class SensitiveAttribute : Attribute;

record Driver(
  string Name,
  [property: Sensitive] string LicenseNumber,
  string Vehicle
);

var d = new Driver("Charles", "DL-12345", "Minivan");

foreach (var prop in typeof(Driver).GetProperties()) {
  var hidden = prop
    .GetCustomAttribute<SensitiveAttribute>() != null;
  var val = hidden ? "[REDACTED]" : prop.GetValue(d);
  Console.WriteLine($"{prop.Name}: {val}");
}

// Name: Charles
// LicenseNumber: [REDACTED]
// Vehicle: Minivan
```

  </template>
</CodeSplitter>

Notice also the `[property: Sensitive]` target on a positional `record`: without `property:`, C# attaches the attribute to the constructor parameter instead of the generated property.

## Assembly Scanning and Type Discovery

Another pattern you'll see in almost every real .NET backend (DI registration, MediatR handlers, EF Core entity configs, plugin loaders) is scanning an assembly for every class that implements an interface or carries an attribute, then instantiating them with `Activator.CreateInstance`:

```csharp{3-4,7,11}
using System.Reflection;

var moduleTypes = Assembly.GetExecutingAssembly()
  .GetTypes()
  .Where(t => typeof(Module).IsAssignableFrom(t)
    && !t.IsInterface
    && t.GetCustomAttribute<ModuleInitializerAttribute>() != null
  );

foreach (var moduleType in moduleTypes) {
  var module = (Module)Activator.CreateInstance(moduleType)!;
  module.Init();
}
// "Initialized the app module"
```

In Node.js/TypeScript, nothing knows a class exists until its file has been `import`ed (so frameworks either make you list every provider in an `@Module({ providers: [...] })` array or walk the filesystem with globs at startup).  In .NET, the assembly already carries a manifest of every type inside it.

::: tip In practice: use Scrutor for DI scanning
In real apps, you rarely hand-roll that `Assembly.GetTypes()` loop just to wire up dependency injection.  [Scrutor](https://github.com/khellang/scrutor) is the standard utility for this -- it adds a fluent `.Scan(...)` extension onto `IServiceCollection` so you can auto-register services by convention or interface in a few lines:

```csharp{1-5}
builder.Services.Scan(scan => scan
  .FromAssemblyOf<Program>()
  .AddClasses(classes => classes.AssignableTo<IService>())
  .AsImplementedInterfaces()
  .WithScopedLifetime());
```
:::

Check out the full side-by-side comparison with TypeScript decorators in [Decorators vs Attributes](../intermediate/decorators-vs-attributes.md#example-module-registration).

## Invoking Methods Dynamically

In JavaScript, calling a method by string name is just bracket indexing (`obj[name](...)`).  In C#, it's more ceremonial via `GetMethod` and `Invoke`, and the runtime checks the parameter count and argument types instead of quietly passing `undefined`:

<CodeSplitter>
  <template #left>

```ts{8}
class Greeter {
  greet(name: string) {
    return `Hello, ${name}!`;
  }
}

const greeter = new Greeter();
const result = (greeter as any)["greet"]("Ada");

console.log(result); // "Hello, Ada!"
```

  </template>
  <template #right>

```csharp{9-10}
using System.Reflection;

class Greeter {
  public string Greet(string name) =>
    $"Hello, {name}!";
}

var greeter = new Greeter();
var method = typeof(Greeter).GetMethod("Greet");
var result = method?.Invoke(greeter, ["Ada"]);

Console.WriteLine(result); // "Hello, Ada!"
```

  </template>
</CodeSplitter>

## The Catch: Performance and Native AOT

Reflection is great for startup wiring, tests, and tooling, ***not*** for tight per-request hot paths:

- **Runtime overhead**: Looking up `PropertyInfo` / `MethodInfo` and calling `.GetValue()` or `.Invoke()` allocates and bypasses normal JIT inlining.  Scanning once at startup (like registering DI services) is fine; doing it inside a loop handling 10,000 requests/sec will show up fast in a profiler.
- **Native AOT and trimming**: When you publish with [Native AOT](https://learn.microsoft.com/en-us/dotnet/core/deploying/native-aot/), the linker strips unreferenced types and metadata to keep the binary small.  Code that relies on `Assembly.GetTypes()` or reflection-based serialization breaks unless those types are explicitly preserved.

::: tip Prefer Source Generators for hot paths and AOT
Modern .NET increasingly replaces runtime reflection with [**Roslyn Source Generators**](./source-generation-roslyn.md).  You write the exact same attributes (like `[JsonSerializable]` in [JSON Serialization](./json-serialization.md#unions)), and the compiler generates plain C# code at build time -- zero startup scanning, zero boxing, and full Native AOT support.
:::

|Approach|Runs When|Startup / Hot-Path Cost|Native AOT Friendly?|Good For|
|--|--|--|--|--|
|**Runtime reflection** (`System.Reflection`)|At runtime|Slower; allocates on invoke|Limited (trimming risks)|Startup DI wiring, plugins, dev tools, tests|
|**Source generators** (Roslyn)|At build time|Zero (emits plain C#)|Yes|Serialization (`JsonSerializerContext`), regex, logging, DI|

## Run the Examples

Each example on this page has a runnable `.NET 11` file-based app in the repo:

|File|What it shows|
|--|--|
|[`inspect-type-metadata.cs`](https://github.com/CharlieDigital/typescript-is-like-csharp/blob/main/src/csharp/fileapps/advanced/reflection/inspect-type-metadata.cs)|Inspecting `typeof(Contact).GetProperties()` and reading values|
|[`read-custom-attributes.cs`](https://github.com/CharlieDigital/typescript-is-like-csharp/blob/main/src/csharp/fileapps/advanced/reflection/read-custom-attributes.cs)|Reading a custom `[Sensitive]` attribute to redact fields|
|[`attribute-module-discovery.cs`](https://github.com/CharlieDigital/typescript-is-like-csharp/blob/main/src/csharp/fileapps/advanced/reflection/attribute-module-discovery.cs)|Scanning an assembly for attributed `Module` implementations|
|[`invoke-method-dynamically.cs`](https://github.com/CharlieDigital/typescript-is-like-csharp/blob/main/src/csharp/fileapps/advanced/reflection/invoke-method-dynamically.cs)|Looking up and invoking a method by name|

```shell
dotnet run src/csharp/fileapps/advanced/reflection/inspect-type-metadata.cs
```

Official docs: [Reflection in .NET](https://learn.microsoft.com/en-us/dotnet/fundamentals/reflection/overview) and [Attributes](https://learn.microsoft.com/en-us/dotnet/csharp/advanced-topics/reflection-and-attributes/).

# Getting Started

## Get the SDK

To get started with .NET, you can download the .NET 11 SDK for your platform from [the official download page](https://dotnet.microsoft.com/en-us/download/dotnet/11.0), or install it with [`mise`](https://mise.jdx.dev/) (this repo includes a `mise.toml` that pins `.NET 11`, Node, and Yarn).

### Quick Setup with `mise`

If you'd rather not manage SDK installers by hand, [`mise`](https://mise.jdx.dev/getting-started.html) manages `.NET`, Node, Yarn, and Bun from one CLI.  Install it for your platform (the shell-specific scripts also wire up shell activation):

::: code-group

```shell [macOS (zsh)]
curl -fsSL https://mise.run/zsh | sh
# Restart your terminal, or: source ~/.zshrc
```

```shell [Linux (bash)]
curl -fsSL https://mise.run/bash | sh
# Restart your terminal, or: source ~/.bashrc
```

```powershell [Windows (PowerShell)]
irm https://mise.run/powershell | iex
# Or via winget: winget install jdx.mise
```

:::

Then install `.NET 11` (or pull all pinned tools from this repo's `mise.toml`):

```shell
# Inside this repo (reads mise.toml: .NET 11, Node 24, Yarn 4)
mise trust && mise install

# Or install .NET 11 globally on your machine
mise use -g dotnet@11
dotnet --version # 11.0.x
```

::: info 🙋🏻‍♀️ Do I need Windows to write C#?
Definitely not!  That's a myth and one of the purposes of this guide is to help shed these myths!

I work on C# on macOS full time and the last startup (VC-backed, $8m seed), the entire team worked on M1 MacBook Pros and we shipped to AWS t4g Arm64 instances.  You definitely do not need Windows to work on C#; the experience in VS Code isn't any different from TypeScript.  Just as you would add the TypeScript language extension to VS Code, install the C# language extension as well.
:::

## Get an IDE

There are three primary IDEs depending on which platform you are on:

|IDE|Platforms|Pricing|Great For...|
|--|--|--|--|
|VS Code|Linux, macOS, Windows|Free|Console apps, web APIs, Blazor web apps; get the [C# extension](https://marketplace.visualstudio.com/items?itemName=ms-dotnettools.csharp) (or the [C# DevKit extension](https://marketplace.visualstudio.com/items?itemName=ms-dotnettools.csdevkit) if you prefer some of the visual features around project and solution management similar to Visual Studio)|
|Cursor|Linux, macOS, Windows|Free|Used the Cursor provided C# extension or install [Dotrush](https://open-vsx.org/extension/nromanov/dotrush)|
|Rider|Linux, macOS, Windows|[Free for non-commercial use](https://www.jetbrains.com/rider/buy/?section=personal&billing=yearly)|All .NET project types, devs who like JetBrains IDEs, devs who need the BEST refactoring tools.|
|Visual Studio|Windows|[Free community license](https://visualstudio.microsoft.com/downloads/)|All .NET project types|

Of course, [you can also use `vim`](https://github.com/OmniSharp/omnisharp-vim)!

::: tip
In general, I find that VS Code with the C# or DevKit extension to be perfectly fine even for large .NET codebases.  I have used it with a 100,000 line codebase at a startup without issues.  I strongly recommend starting there since you are probably already using it for your TypeScript work!

Where Jetbrains Rider shines is when you need to do complex refactorings.
:::

## Use File-Based Apps (.NET 10 / .NET 11)

Introduced with .NET 10, [file-based apps](https://learn.microsoft.com/en-us/dotnet/core/sdk/file-based-apps) are the easiest way to try C# without a project file.  Just create a file and you're ready to go:

```bash
mkdir file-app-demo
cd file-app-demo
echo 'Console.WriteLine("Easy!");' > app.cs
dotnet run app.cs
# Easy!
```

If you've cloned this repo, you can run any of the standalone examples under [`src/csharp/fileapps/`](https://github.com/CharlieDigital/typescript-is-like-csharp/tree/main/src/csharp/fileapps) the same way:

```bash
dotnet run src/csharp/fileapps/getting-started/app.cs
```

Use `#:include helper.cs` to pull in another source file and `#:package` to add a NuGet package.  The [.NET 11 SDK](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-11/sdk) also supports `dotnet run app.cs -e KEY=VALUE` and `dotnet format app.cs`, and you can convert a file-based app to a full `.csproj` whenever it outgrows a single file.

::: tip Reflection and JSON
In .NET 11, file-based apps default to `PublishAot=true`, which turns off reflection-based `System.Text.Json`.  Add `#:property PublishAot=false` at the top of the file when calling `JsonSerializer.Serialize(...)`, or use a source-generated `JsonSerializerContext`.
:::

This is the easiest way to start writing simple console apps and you can even build web APIs by adding in standard packages and SDKs!

```csharp
#:sdk Microsoft.NET.Sdk.Web
// 👆 This line pulls in the Web API SDK

Console.WriteLine("App starting");

// 👇 Now configure and start the web server
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello World!"); // 👈 A single endpoint

app.Run();

// dotnet run app.cs
// curl http://localhost:5000 -> "Hello World!"
```

::: info What happened to Polyglot Notebooks?
Microsoft deprecated the Polyglot Notebooks extension and .NET Interactive in spring 2026 ([announcement](https://github.com/dotnet/interactive/issues/4163)).  All the old notebook examples from this repo now live as runnable file-based apps under [`src/csharp/fileapps/`](https://github.com/CharlieDigital/typescript-is-like-csharp/tree/main/src/csharp/fileapps).
:::

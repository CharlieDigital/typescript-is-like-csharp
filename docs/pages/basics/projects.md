# Packages and Projects

C# projects are analogous to Node packages.  When you add packages from [Nuget](https://www.nuget.org/) (.NET's package registry), they get registered in the `.csproj` file.  Likewise, when packages from [NPM](https://www.npmjs.com/) are added to a Node.js project, it is registered in `package.json`

## Adding Projects and References

Both support the concept of projects. In .NET, these are sometimes called "libraries" which are compiled into binary assemblies (unlike TypeScript which retains text as it is compiled to JavaScript).

Typically, C# projects will have a solution file which you can think of as being equivalent to a workspace config for Node.js projects.  When you add additional projects, these need to be registered in the solution.  Since .NET 10, `dotnet new sln` creates a [`.slnx`](https://learn.microsoft.com/en-us/dotnet/core/tools/dotnet-sln) file, which is just a small XML file (the old `.sln` was an opaque text format that I would avoid editing manually).  This repo has a real one: [`typescript-is-like-csharp.slnx`](https://github.com/CharlieDigital/typescript-is-like-csharp/blob/main/typescript-is-like-csharp.slnx).

```xml
<Solution>
  <Project Path="src/csharp/webapi-controllers/webapi-controllers.csproj" />
  <Project Path="src/csharp/webapi-minimal/webapi-minimal.csproj" />
</Solution>
```

For Node, different package managers have different workspace configurations.  Here, [we'll look at npm workspaces](https://docs.npmjs.com/cli/v11/using-npm/workspaces/).  There's a bit more setup required and it's different depending on your preferred package manager.

### Setting Up the Workspace

<CodeSplitter>
  <template #left>

```shell
# TypeScript (npm workspaces)
# root
#  └ packages
#    └ core/package.json
#    └ api/package.json
# package.json (with "workspaces")

# At /root
npm init -y
# Then add to package.json:
#   "private": true,
#   "workspaces": ["packages/*"]

# Add new packages
npm init -w packages/core -y
npm init -w packages/api -y
```

  </template>
  <template #right>

```shell
# C# setup for multi-project workspace
# root
#  └ core
#    └ core.csproj
#  └ api
#    └ api.csproj
# root.slnx

# At /root
dotnet new sln -n root # Creates root.slnx

# Add new projects
# Class library (like a package; no entry point)
dotnet new classlib -o core
dotnet new webapi -o api

# Register them in root.slnx
dotnet sln add core api
```

  </template>
</CodeSplitter>

### Referencing and Targeting

Once the packages exist, we need to wire one to the other and then run commands against a specific one:

<CodeSplitter>
  <template #left>

```shell
# TypeScript (npm workspaces)
# Add a reference from api to core:
# in packages/api/package.json
#   "dependencies": { "@acme/core": "*" }
npm install # Symlinks packages/core into node_modules

# Add a remote package to just the api package
npm install zod -w @acme/api

# Build just the api package
npm run build -w @acme/api

# Run a script in every package that has one
npm run test --workspaces --if-present
```

  </template>
  <template #right>

```shell
# C#
# Add a reference from api to core
dotnet reference add core --project api

# Add a remote package to just the api project
dotnet package add Serilog --project api

# Build just the api project
dotnet build api

# Test everything in the solution
dotnet test
```

  </template>
</CodeSplitter>

::: warning npm does not do `workspace:*`
If you've used pnpm or Yarn Berry, you may reach for `"@acme/core": "workspace:*"`.  npm does not support the `workspace:` protocol, so use `*` or a semver range that matches the local package's version.  npm will then link the workspace instead of fetching from the registry.
:::

The `-w` flag is npm's way of saying "run this in that package," which is what `dotnet build api` does by pointing at the project folder.  Here's a quick cheat sheet:

|Workflow|npm|.NET|
|--|--|--|
|**Target one package**|`npm run build -w @acme/api`|`dotnet build api`|
|**Target all packages**|`npm run test --workspaces --if-present`|`dotnet test` (at the solution root)|
|**Add a remote package**|`npm install zod -w @acme/api`|`dotnet package add Serilog --project api`|
|**Add a local package**|`"@acme/core": "*"` in `package.json`|`dotnet reference add core --project api`|
|**Run a tool once**|`npx some-tool`|`dnx some-tool` (see [dnx](https://learn.microsoft.com/en-us/dotnet/core/tools/dotnet-tool-exec))|
|**Repeatable install in CI**|`npm ci`|`dotnet restore --locked-mode`|
|**Shared config**|`tsconfig.base.json` with `extends`|`Directory.Build.props` (and `Directory.Packages.props` for shared package versions)|

The basic `add package` commands are covered in [CLI and Tooling](./cli-tooling.md) so I won't repeat them here.

## Executing Commands

In Node, `package.json` has a `"scripts"` map and `npm run <script>` runs it (`npm run build -w @acme/api` to target a single workspace package).  It's so convenient that most of us treat it as the project's task runner.

.NET's `.csproj` doesn't have an equivalent `"scripts"` map.  Instead, it can execute pre- and post-build commands.  For everything else, teams usually pick one of these:

- **MSBuild `<Target>`s** (below) for things that hang off the build
- [Local dotnet tools](https://learn.microsoft.com/en-us/dotnet/core/tools/global-tools#install-a-local-tool) pinned in `.config/dotnet-tools.json` and restored with `dotnet tool restore`
- Shell scripts, or a lightweight task runner like [`mise` tasks](https://mise.jdx.dev/tasks/) or [`just`](https://github.com/casey/just)

I'll admit that none of these feel as frictionless as `npm run` (this is one place where Node has the better DX).

To execute pre- or post- commands in a `.csproj`, we need to use declarative XML like this:

```xml{10-14,28-34}
<Project Sdk="Microsoft.NET.Sdk.Web">

  <PropertyGroup>
    <TargetFramework>net11.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Microsoft.AspNetCore.OpenApi" Version="11.0.0" />
    <PackageReference Include="Microsoft.Extensions.ApiDescription.Server" Version="11.0.0">
      <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
      <PrivateAssets>all</PrivateAssets>
    </PackageReference>
  </ItemGroup>

  <!--
    This property group contains the directives for generating the
    OpenAPI specification.
  -->
  <PropertyGroup>
    <!-- The output directory (placed one level up in this case) -->
    <OpenApiDocumentsDirectory>../openapi-spec</OpenApiDocumentsDirectory>
    <!-- The file name -->
    <OpenApiGenerateDocumentsOptions>--file-name api-spec</OpenApiGenerateDocumentsOptions>
  </PropertyGroup>

  <!-- This section is a set of post-build commands -->
  <Target Name="GenerateSpec" AfterTargets="Build" Condition="$(Configuration)=='Gen' Or $(GEN)=='true'">
    <Message Text="Generating OpenAPI schema file." Importance="high" />

    <!-- Generate TS bindings for the web app -->
    <Exec Command="yarn gen" WorkingDirectory="../vue-spa" />
  </Target>
</Project>
```

Like packages in a workspace in a typical TypeScript project, .NET projects can reference other local projects as well (we did that above with `dotnet reference add`).

File-based apps can do this too with a directive at the top of the file:

```csharp
#:project ../core/core.csproj

Console.WriteLine(core.Class1.Hi());
```

We covered file-based apps in [Getting Started](../getting-started.md).

You can learn more about the `.csproj` format in [the documentation](https://learn.microsoft.com/en-us/visualstudio/msbuild/msbuild-reference?view=vs-2022).

# TypeScript is Like C#

See: https://typescript-is-like-csharp.chrlschn.dev

This repository publishes a set of docs that is aimed at helping teams that are evaluating options beyond TypeScript.  (Or alternatively, if you are a C# developer trying to map concepts to JavaScript/TypeScript).  It is meant to help educate and clear up some myths and misconceptions around C# and modern .NET.

Many teams may find themselves in this position after dealing with TypeScript issues and the reality that the underlying runtime is still JavaScript and all that implies.  It may be the case that your team ran into runtime issues with types, challenges at dev time as developers abuse TypeScript's dynamic and flexible type system, a lot of verbosity with authoring type schemas for validation, or gaps and issues with common Node.js ecosystem ORMs like Prisma.

Particularly on the backend, the dynamic type system of JS (and therefore, TS) can be a bane when it comes to ensuring data quality and system correctness.

I hope that these docs can help convince you that C# is a very realistic pathway if your team is already comfortable with TypeScript and frameworks like Nest.js.

Check out the published docs ***and please leave feedback***!

## Editions

| Language | Guide | Repo | AI Translated |
| --- | --- | --- | --- |
| TypeScript | https://typescript-is-like-csharp.chrlschn.dev | https://github.com/CharlieDigital/typescript-is-like-csharp | No |
| Python | https://python-is-like-csharp.chrlschn.dev | https://github.com/CharlieDigital/python-is-like-csharp | Yes |
| Rust | https://rust-is-like-csharp.chrlschn.dev | https://github.com/CharlieDigital/rust-is-like-csharp | Yes |

## Contributing

👋🏼 Hey there, interested in contributing?

Fork and make a PR!  Most of this repo is simply markdown so it's easy to contribute.

To run locally (uses [`mise`](https://mise.jdx.dev/) to pin `.NET 11`, Node, and Yarn 4):

```shell
# Install pinned toolchains (.NET 11 SDK, Node 24, Yarn 4)
mise install

# Install docs dependencies
mise exec -- yarn --cwd docs install

# Run the docs dev server from the root
mise exec -- yarn --cwd docs docs:dev
```

## Code Examples

To test your code examples:

### TypeScript

1. Use [TypeScript Playground](https://www.typescriptlang.org/play/?#)
2. For more comprehensive examples, create a sample project in `src/typescript`
3. Use `src/typescript/js-notebook.dib` for simple JavaScript examples

### C#

1. Run or add a standalone `.NET 11` file-based app under `src/csharp/fileapps/` (mirrored to `docs/pages/` paths):
   ```shell
   dotnet run src/csharp/fileapps/getting-started/app.cs
   ```
2. Create a full project and add it to the top-level solution (`typescript-is-like-csharp.slnx`).

> 💡 Microsoft deprecated Polyglot Notebooks / `.NET Interactive` in spring 2026, so the old `src/csharp/csharp-notebook.dib` has been migrated to standalone runnable file-based apps under `src/csharp/fileapps/`.

## Authoring Tips

The code splitter is a custom Vue component.

To use the code splitter:

````html
<CodeSplitter>
  <template #left>

    ```ts
    // TS/JS code goes here
    ```

  </template>
  <template #right>

   ```csharp
   // C# code goes here
   ```

  </template>
</CodeSplitter>
````

> 💡 ***Note*** the extra space after the opening `<template>` and before the closing `</template>`.  This is necessary for the VitePress pre-processor.

In some cases, you may only need to write code for either JS/TS or C#.  In these cases, just use normal markdown code fences.

For callouts:

```
::: info
This is an info box.
:::

::: tip
This is a tip.
:::

::: warning
This is a warning.
:::

::: danger
This is a dangerous warning.
:::

::: details
This is a details block.
:::
```

## Guidelines

- Focus on educating; you don't have to be able to fill in both sides (C# and JS); you can fill in one side and leave the other "WIP".
- Write clear, concise, and easy to follow examples
- Try to distill the examples down to the simplest use case that demonstrates the core of the idea; complex examples can be hard to grasp (but are sometimes unavoidable).
- Use [VitePress markdown extensions](https://vitepress.dev/guide/markdown) where appropriate including code line highlighting.
- When relevant, add links to documentation to interested readers can follow up and learn more!

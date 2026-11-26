# Global Using

C# 10 introduced **global `using` directives**.  Add one for a namespace your project uses often, and you can skip repeating that `using` in every file.

In JavaScript/TypeScript, a similar effect can be achieved, but it requires additional tooling or manual effort. One common approach is to create an `index.ts` file that aggregates and exports modules from multiple files, which can then be imported in other parts of the application. While this reduces the number of import statements, it still requires explicit manual construction of the export module and doesn’t provide the same level of automation as C#'s global `using`.

## Basics

> 👋🏼 Interested in contributing?

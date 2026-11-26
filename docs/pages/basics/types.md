# Types

A quick overview of the built-in types (see the docs for more details):

|JS/TS|C#|Notes|
|--|--|--|
|`string`|`string`|Strings in C# must always be double quoted `""`.|
|`string`|`char`|Character types in C# are distinct from strings and use single quotes `''`|
|`number`|`int`|There are several `int` types.  The default `int` is a 32-bit signed integer ([see the docs](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/integral-numeric-types)).|
|`number`|`decimal`|Decimal type with fixed degree of precision ([see the docs](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/floating-point-numeric-types))|
|`number`|`float`|Decimal type with a floating precision|
|`boolean`|`bool`||
|`object`|`object`|Aside from C#'s `dynamic`, objects cannot be freely manipulated to attach new properties and functions.|

- [C# built-in types](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/built-in-types)
- [JavaScript built-in types](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Data_structures)
- [Unions and closed hierarchies](./unions-and-closed-hierarchies.md) (new in C# 15)

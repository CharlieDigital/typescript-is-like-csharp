// Demonstrates: lambda list foreach
// Guide: docs/pages/basics/functions.md#lambda-list-foreach
// Run:   dotnet run src/csharp/fileapps/basics/functions/lambda-list-foreach.cs

using System.Collections.Generic;
using System.Linq;

var fn = (string msg) => Console.WriteLine(msg);

fn("Hello, World!");

var contacts = new List<string> { "Allie", "Stella", "Carson" };
contacts.ForEach(fn);

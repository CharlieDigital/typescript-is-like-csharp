// Demonstrates: tuple vs anonymous
// Guide: docs/pages/basics/destructuring-spread.md#tuple-vs-anonymous
// Run:   dotnet run src/csharp/fileapps/basics/destructuring-spread/tuple-vs-anonymous.cs

var socials = (GitHub: "https://...", LinkedIn: "https://...");

var socialsObj = new {
  GitHub = "https://...",
  LinkedIn = "https://..."
};

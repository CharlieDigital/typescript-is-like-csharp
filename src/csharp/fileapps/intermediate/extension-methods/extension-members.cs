// Demonstrates: Extension members
// Guide: docs/pages/intermediate/extension-methods.md#extension-members
// Run:   dotnet run src/csharp/fileapps/intermediate/extension-methods/extension-members.cs

var contact = new Contact("Didi", "Cheng");
Console.WriteLine(contact.DisplayName);

file static class ContactExtensions
{
    extension(Contact contact)
    {
        public string DisplayName =>
          $"{contact.FirstName} {contact.LastName}";
    }
}

public record Contact(string FirstName, string LastName);

using Microsoft.AspNetCore.Http.HttpResults;

namespace OpenApiExample.Endpoints;

public class ContactsEndpoint : IEndpoint {
  public void MapEndpoints(IEndpointRouteBuilder endpoints) {
    var group = endpoints.MapGroup("/contacts").WithTags("Contacts");

    group.MapGet("/", ListAsync).WithName("ListContacts");
    group.MapPost("/", CreateAsync).WithName("CreateContact");
  }

  /// <summary>Returns all contacts.</summary>
  /// <returns>The list of contacts.</returns>
  private static Ok<List<Contact>> ListAsync(ContactsHandler handler) =>
    handler.List();

  /// <summary>Creates a new contact.</summary>
  /// <param name="request">The contact's name fields.</param>
  /// <param name="handler">Injected endpoint handler.</param>
  /// <returns>The newly created contact.</returns>
  private static Created<Contact> CreateAsync(
    CreateContactRequest request,
    ContactsHandler handler
  ) => handler.Create(request);
}

public class ContactsHandler : IEndpointHandler {
  private static readonly List<Contact> Contacts = [
    new(1, "Ada", "Lovelace"),
    new(2, "Alan", "Turing")
  ];

  public Ok<List<Contact>> List() => TypedResults.Ok(Contacts);

  public Created<Contact> Create(CreateContactRequest request) {
    var contact = new Contact(Contacts.Count + 1, request.FirstName, request.LastName);
    Contacts.Add(contact);
    return TypedResults.Created($"/contacts/{contact.Id}", contact);
  }
}

/// <summary>A contact stored by the API.</summary>
/// <param name="Id">Unique contact identifier.</param>
/// <param name="FirstName">Contact's first name.</param>
/// <param name="LastName">Contact's last name.</param>
public record Contact(int Id, string FirstName, string LastName);

/// <summary>Payload for creating a contact.</summary>
/// <param name="FirstName">Contact's first name.</param>
/// <param name="LastName">Contact's last name.</param>
public record CreateContactRequest(string FirstName, string LastName);

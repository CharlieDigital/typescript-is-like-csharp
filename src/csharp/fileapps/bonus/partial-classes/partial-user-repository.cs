// Demonstrates: partial user repository
// Guide: docs/pages/bonus/partial-classes.md#partial-user-repository
// Run:   dotnet run src/csharp/fileapps/bonus/partial-classes/partial-user-repository.cs

// Every partial declaration below compiles into one UserRepository class
var repository = new UserRepository();

Console.WriteLine(repository.GetType().Name);

class User { }

partial class UserRepository {
  partial void Delete(string id);
}

partial class UserRepository {
  User[] ReadAll() => Array.Empty<User>();

  User[] ReadSome(string filter) => Array.Empty<User>();
}

partial class UserRepository {
  void Create(User user) { }

  void Update(User user) { }
}

partial class UserRepository {
  partial void Delete(string id) {
    // Actual implementation here
  }
}

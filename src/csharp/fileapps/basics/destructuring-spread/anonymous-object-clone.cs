// Demonstrates: anonymous object clone
// Guide: docs/pages/basics/destructuring-spread.md#anonymous-object-clone
// Run:   dotnet run src/csharp/fileapps/basics/destructuring-spread/anonymous-object-clone.cs

var ada = new {
  FirstName = "Ada",
  LastName = "Lovelace"
};

var charles = new {
  FirstName = "Charles",
  LastName = "Babbage",
  Nickname = "Chuck"
};

var adaClone = new {
  ada.FirstName,
  ada.LastName,
};

Console.WriteLine(adaClone); // { FirstName = Ada, LastName = Lovelace }

var who = new {
  ada.FirstName,
  ada.LastName,
  charles.Nickname
};

Console.WriteLine(who); // { FirstName = Ada, LastName = Lovelace, Nickname = Chuck }

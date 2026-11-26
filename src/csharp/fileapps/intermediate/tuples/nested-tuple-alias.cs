// Demonstrates: nested tuple alias
// Guide: docs/pages/intermediate/tuples.md#nested-tuple-alias
// Run:   dotnet run src/csharp/fileapps/intermediate/tuples/nested-tuple-alias.cs

using Profile = (
  string Name,
  (
    string Handle,
    Platform Platform
  )[] Socials
);

Profile[] GetProfiles() => new[] {
  ("Charles", new[] {
    ("@chrlschn", Platform.Mastodon),
    ("@chrlschn", Platform.Bluesky),
  }),
  ("Sandra", new[] {
    ("@sndrchn", Platform.Threads)
  }),
};

var profiles = GetProfiles();
Console.WriteLine(profiles[0].Name);
Console.WriteLine(profiles[0].Socials[0].Handle);
Console.WriteLine(profiles[1].Name);
Console.WriteLine(profiles[1].Socials[0].Handle);

enum Platform { Mastodon, Bluesky, Threads }

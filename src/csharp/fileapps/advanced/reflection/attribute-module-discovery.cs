// Demonstrates: attribute module discovery
// Guide: docs/pages/advanced/reflection.md#assembly-scanning-and-type-discovery
// Run:   dotnet run src/csharp/fileapps/advanced/reflection/attribute-module-discovery.cs

using System.Reflection;

// Runtime reflection
var moduleTypes = Assembly.GetExecutingAssembly()
  .GetTypes()
  .Where(t => typeof(Module).IsAssignableFrom(t)
    && !t.IsInterface
    && t.GetCustomAttribute<ModuleInitializerAttribute>() != null
  );

foreach (var moduleType in moduleTypes) {
  var module = (Module)Activator.CreateInstance(moduleType);
  module.Init();
}

interface Module {
  void Init();
}

[AttributeUsage(AttributeTargets.Class)]
class ModuleInitializerAttribute : Attribute { }

[ModuleInitializer]
class AppModule : Module {
  public void Init() => Console.WriteLine("Initialized the app module");
}

class OtherModule : Module {
  public void Init() => Console.WriteLine("Initialized the other module");
}

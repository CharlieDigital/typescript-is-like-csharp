// Demonstrates: generic class constraint
// Guide: docs/pages/basics/generics.md#generic-class-constraint
// Run:   dotnet run src/csharp/fileapps/basics/generics/generic-class-constraint.cs

var pixel = new AndroidPhone();
var iphone = new ApplePhone();

var fixer = new Fixer<MobileDevice>(pixel);
fixer.Fix(); // "Rebooting the device..."

class MobileDevice {
  public void Reboot() {
    Console.WriteLine("Rebooting the device...");
  }
}

class AndroidPhone : MobileDevice { }
class ApplePhone : MobileDevice { }

class Fixer<TDevice>(TDevice device) where TDevice : MobileDevice {
  public void Fix() {
    device.Reboot();
  }
}

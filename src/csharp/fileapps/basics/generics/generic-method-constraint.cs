// Demonstrates: generic method constraint
// Guide: docs/pages/basics/generics.md#generic-method-constraint
// Run:   dotnet run src/csharp/fileapps/basics/generics/generic-method-constraint.cs

var pixel = new AndroidPhone();
var iphone = new ApplePhone();

var fixer = new Fixer();
fixer.Fix(pixel); // "Rebooting the device..."

class MobileDevice {
  public void Reboot() {
    Console.WriteLine("Rebooting the device...");
  }
}

class AndroidPhone : MobileDevice { }
class ApplePhone : MobileDevice { }

class Fixer {
  public void Fix<TDevice>(TDevice device)
    where TDevice : MobileDevice {
    device.Reboot();
  }
}

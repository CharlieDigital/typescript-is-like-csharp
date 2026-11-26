// Demonstrates: class inheritance
// Guide: docs/pages/basics/classes.md#class-inheritance
// Run:   dotnet run src/csharp/fileapps/basics/classes/class-inheritance.cs

var pixel = new AndroidPhone();
pixel.Call(1234567); // "Calling: 1234567"

var iphone = new ApplePhone();
iphone.Call(1234567); // "Calling: 1234567"

class MobileDevice {
  public void Call(int recipient) {
    Console.WriteLine($"Calling: {recipient}");
  }
}

class AndroidPhone : MobileDevice { }

class ApplePhone : MobileDevice { }

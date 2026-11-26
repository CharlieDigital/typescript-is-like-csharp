// Demonstrates: abstract classes
// Guide: docs/pages/basics/classes.md#abstract-classes
// Run:   dotnet run src/csharp/fileapps/basics/classes/abstract-classes.cs

var pixel = new AndroidPhone();
pixel.PowerOn(); // "Powering Android device on"
pixel.ConnectCable(); // "Connecting USB-C..."

var iphone = new ApplePhone(14);
iphone.PowerOn(); // "Powering Apple device on"
iphone.ConnectCable(); // "Connecting Lighting cable..."

abstract class MobileDevice {
  public void Call(int recipient) {
    Console.WriteLine($"Calling: {recipient}");
  }

  public abstract void PowerOn();

  public virtual void ConnectCable() {
    Console.WriteLine("Connecting USB-C...");
  }
}

class AndroidPhone : MobileDevice {
  public override void PowerOn() {
    Console.WriteLine("Powering Android device on...");
  }
}

class ApplePhone(int version) : MobileDevice {
  public override void PowerOn() {
    Console.WriteLine("Powering Apple device on...");
  }

  public override void ConnectCable() {
    if (version < 15) {
      Console.WriteLine("Connecting Lightning cable...");
    } else {
      Console.WriteLine("Connecting USB-C...");
    }
  }
}

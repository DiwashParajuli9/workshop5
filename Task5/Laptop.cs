using System;

public class Laptop : ElectronicDevice
{
    // Constructor
    public Laptop(string brand, double price) : base(brand, price) { }

    // Device-specific method
    public void TurnOnBattery()
    {
        Console.WriteLine("Battery turned on (simulate)");
    }

    // Override abstract method
    public override void ShowInfo()
    {
        Console.WriteLine($"Laptop Brand: {Brand}");
        Console.WriteLine($"Laptop Price: ${Price:F2}");
        Console.WriteLine("Device Type: Laptop");
    }
}
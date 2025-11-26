using System;

public class Smartphone : ElectronicDevice
{
    // Constructor
    public Smartphone(string brand, double price) : base(brand, price) { }

    // Device-specific method
    public void EnableCamera()
    {
        Console.WriteLine("Camera enabled (simulate)");
    }

    // Override abstract method
    public override void ShowInfo()
    {
        Console.WriteLine($"Smartphone Brand: {Brand}");
        Console.WriteLine($"Smartphone Price: ${Price:F2}");
        Console.WriteLine("Device Type: Smartphone");
    }
}
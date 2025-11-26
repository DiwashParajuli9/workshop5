// Laptop
public class Laptop : ElectronicDevice
{
    public Laptop(string brand, double price) : base(brand, price) { }

    public void TurnOnBattery()
    {
        Console.WriteLine("Battery turned on (simulate)");
    }

    public override void ShowInfo()
    {
        // TODO: show brand, price and mention it's a laptop
    }
}
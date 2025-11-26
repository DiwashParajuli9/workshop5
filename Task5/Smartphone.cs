// Smartphone
public class Smartphone : ElectronicDevice
{
    public Smartphone(string brand, double price) : base(brand, price) { }

    public void EnableCamera()
    {
        Console.WriteLine("Camera enabled (simulate)");
    }

    public override void ShowInfo()
    {
        // TODO: show brand, price and mention it's a smartphone
    }
}
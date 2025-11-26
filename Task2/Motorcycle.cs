// Motorcycle.cs
public class Motorcycle : Vehicle
{
    public bool HasCarrier { get; set; }

    public Motorcycle(string brand, double speed, bool hasCarrier) : base(brand, speed)
    {
        // TODO
    }

    public override void DisplayInfo()
    {
        // TODO: call base.DisplayInfo() and show HasCarrier
    }
}

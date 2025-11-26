// Vehicle.cs
public class Vehicle
{
    public string Brand { get; set; }
    public double Speed { get; set; }

    public Vehicle(string brand, double speed)
    {
        // TODO: set properties
    }

    public void Start() => Console.WriteLine("Vehicle started");
    public void Stop()  => Console.WriteLine("Vehicle stopped");

    public virtual void DisplayInfo()
    {
        // TODO: display brand and speed
    }
}
// Car.cs
public class Car : Vehicle
{
    public int Seats { get; set; }

    public Car(string brand, double speed, int seats) : base(brand, speed)
    {
        // TODO
    }

    public override void DisplayInfo()
    {
        // TODO: call base.DisplayInfo() and show seats
    }
}
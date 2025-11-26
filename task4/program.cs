using System;

class Program
{
    static void Main(string[] args)
    {
        VehicleAbstract car = new CarConcrete();
        VehicleAbstract bike = new BikeConcrete();

        car.Display();
        car.StartEngine();
        car.StopEngine();

        bike.Display();
        bike.StartEngine();
        bike.StopEngine();
    }
}
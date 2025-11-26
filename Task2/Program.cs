using System;

class Program
{
    static void Main(string[] args)
    {
        Vehicle v = new Vehicle("Generic", 60);
        v.DisplayInfo();
        v.Start();
        v.Stop();
        Console.WriteLine();

        Car car = new Car("Toyota", 120, 5);
        car.DisplayInfo();
        Console.WriteLine();

        Motorcycle bike = new Motorcycle("Honda", 90, true);
        bike.DisplayInfo();
    }
}
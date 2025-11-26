using System;

class Program
{
    static void Main()
    {
        ElectronicsStore store = new ElectronicsStore();

        Laptop myLaptop = new Laptop("Dell", 1200);
        Smartphone myPhone = new Smartphone("Samsung", 800);

        store.AddDevice(myLaptop);
        store.AddDevice(myPhone);

        store.ShowAllDeviceDetails();
    }
}
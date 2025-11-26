using System;
using System.Collections.Generic;

public class ElectronicsStore
{
    private List<ElectronicDevice> devices = new List<ElectronicDevice>();

    public void AddDevice(ElectronicDevice device)
    {
        if (device == null)
            throw new ArgumentNullException(nameof(device), "Device cannot be null.");
        devices.Add(device);
    }

    public void RemoveDevice(ElectronicDevice device)
    {
        if (device == null)
            throw new ArgumentNullException(nameof(device), "Device cannot be null.");
        devices.Remove(device);
    }

    public void ShowAllDeviceDetails()
    {
        foreach (var device in devices)
        {
            device.ShowInfo();

            // Downcast to call device-specific methods
            if (device is Laptop laptop)
            {
                laptop.TurnOnBattery();
            }
            else if (device is Smartphone smartphone)
            {
                smartphone.EnableCamera();
            }

            Console.WriteLine("--------------------------");
        }
    }
}
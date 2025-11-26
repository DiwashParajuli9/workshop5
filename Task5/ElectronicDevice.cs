using System;

public abstract class ElectronicDevice
{
    private string brand;
    private double price;

    public string Brand
    {
        get => brand;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Brand cannot be empty.");
            brand = value;
        }
    }

    public double Price
    {
        get => price;
        set
        {
            if (value < 0)
                throw new ArgumentException("Price cannot be negative.");
            price = value;
        }
    }

    public ElectronicDevice(string brand, double price)
    {
        Brand = brand;
        Price = price;
    }

    public abstract void ShowInfo();
}
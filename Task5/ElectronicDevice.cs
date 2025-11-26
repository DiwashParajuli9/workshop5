public abstract class ElectronicDevice
{
    private string brand;
    private double price;

    public string Brand
    {
        get => brand;
        set { /* TODO: possible validation */ brand = value; }
    }

    public double Price
    {
        get => price;
        set { /* TODO: non-negative validation */ price = value; }
    }

    public ElectronicDevice(string brand, double price)
    {
        // TODO: set fields/properties
    }

    public abstract void ShowInfo();
}
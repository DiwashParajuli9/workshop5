// ElectronicsStore
public class ElectronicsStore
{
    private List<ElectronicDevice> devices = new List<ElectronicDevice>();

    public void AddDevice(ElectronicDevice device) => devices.Add(device);
    public void RemoveDevice(ElectronicDevice device) => devices.Remove(device);

    public void ShowAllDeviceDetails()
    {
        foreach (var d in devices)
        {
            d.ShowInfo();
            // TODO: downcast to Laptop or Smartphone to call TurnOnBattery/EnableCamera
            // Example pattern:
            // if (d is Laptop l) l.TurnOnBattery();
            // else if (d is Smartphone s) s.EnableCamera();
        }
    }
}
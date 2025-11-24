
public class ElectronicsStore
{
    private List<ElectronicDevice> devices = new List<ElectronicDevice>();

    public void AddDevice(ElectronicDevice device)
    {
        devices.Add(device);
        Console.WriteLine($"{device.Brand} added to store.");
    }

    public void RemoveDevice(ElectronicDevice device)
    {
        devices.Remove(device);
        Console.WriteLine($"{device.Brand} removed from store.");
    }

    public void ShowAllDeviceDetails()
    {
        Console.WriteLine("\n--- Device Details in Store ---");

        foreach (var device in devices)
        {
            device.ShowInfo();  // Polymorphism

            // Downcasting to call child-specific methods
            if (device is Laptop lap)
                lap.TurnOnBattery();

            if (device is Smartphone phone)
                phone.EnableCamera();

            Console.WriteLine();
        }
    }
}
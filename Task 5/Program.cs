

class Program
{
    static void Main(string[] args)
    {
        // Create devices
        Laptop laptop1 = new Laptop("Acer", 1400);
        Smartphone phone1 = new Smartphone("Samsung", 900);

        // Create store
        ElectronicsStore store = new ElectronicsStore();

        // Add devices
        store.AddDevice(laptop1);
        store.AddDevice(phone1);

        Console.WriteLine();

        // Display details of all devices
        store.ShowAllDeviceDetails();

        Console.ReadLine();
    }
}
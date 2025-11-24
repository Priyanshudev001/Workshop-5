

class Program
{
    static void Main(string[] args)
    {
        // Car object
        Car car = new Car();
        car.Display();         // inherited concrete method
        car.StartEngine();     // implemented method
        car.StopEngine();      // implemented method

        Console.WriteLine();

        // Bike object
        Bike bike = new Bike();
        bike.Display();        // inherited concrete method
        bike.StartEngine();    // implemented method
        bike.StopEngine();     // implemented method

        Console.ReadLine();
    }
}
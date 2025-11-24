class Program
{
    static void Main(string[] args)
    {
        Car car = new Car();
        car.Brand = "Toyota";
        car.Speed = 180;
        car.Seats = 5;

        Motorcycle moto = new Motorcycle();
        moto.Brand = "Yamaha";
        moto.Speed = 120;
        moto.HasCarrier = true;

        // Car actions
        car.Start();
        car.DisplayInfo();
        car.Stop();

        Console.WriteLine();

        // Motorcycle actions
        moto.Start();
        moto.DisplayInfo();
        moto.Stop();
    }
}

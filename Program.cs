namespace Assignment_7._4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ParkingSystem parkingSystem = new ParkingSystem(1, 1, 0);
            parkingSystem.AddCar(1);
            parkingSystem.AddCar(2);
            parkingSystem.AddCar(3);
            parkingSystem.AddCar(1);
        }
    }
}

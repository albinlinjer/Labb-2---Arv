namespace Labb_2___Arv
{
    using System;
    using System.Diagnostics;
    using System.Media;
    class Program
    {
        static void Main(string[] args)
        {
            List<Vehicle> fleet = new List<Vehicle>
        {
            new Car(),
            new Truck(),
            new Moped(),
            new Sedan(),
            new SUV()
        };

            foreach (var vehicle in fleet)
            {
                Console.WriteLine($"\nStarting {vehicle.GetType().Name}:");
                vehicle.StartEngine();
            }

        }
    }
}

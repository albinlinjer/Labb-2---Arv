using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb_2___Arv
{
    public class Car : Vehicle
    {
        public int NumberOfDoors { get; set; }

        public Car(string brand = "Volvo", string model = "XC60", int year = 2022, string fuelType = "Hybrid", int maxSpeed = 220, int numberOfDoors = 5)
            : base(brand, model, year, fuelType, maxSpeed)
        {
            NumberOfDoors = numberOfDoors;
        }

        public override void StartEngine()
        {
            Console.WriteLine("Car engine starts: Wrooooom!");
        }

        public void OpenTrunk()
        {
            Console.WriteLine("Trunk is now open.");
        }
    }
}

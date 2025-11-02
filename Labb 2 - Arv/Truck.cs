using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb_2___Arv
{
    public class Truck : Vehicle
    {
        public int LoadCapacity { get; set; }

        public Truck(string brand = "Scania", string model = "R500", int year = 2021, string fuelType = "Diesel", int maxSpeed = 120, int loadCapacity = 20000)
            : base(brand, model, year, fuelType, maxSpeed)
        {
            LoadCapacity = loadCapacity;
        }

        public override void StartEngine()
        {
            Console.WriteLine("Truck engine starts: Grrrrrrrrr!");
        }

        public void DumpLoad()
        {
            Console.WriteLine("Dumping the load...");
        }
    }
}

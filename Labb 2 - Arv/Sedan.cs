using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb_2___Arv
{
    public class Sedan : Car
    {
        public bool HasSunroof { get; set; }

        public Sedan(string brand = "BMW", string model = "320i", int year = 2022, string fuelType = "Petrol", int maxSpeed = 200, int numberOfDoors = 3, bool hasSunroof = true)
            : base(brand, model, year, fuelType, maxSpeed)
        {
            HasSunroof = hasSunroof;
        }

        public void ToggleSunroof()
        {
            Console.WriteLine("Sunroof toggled.");
        }
    }
}

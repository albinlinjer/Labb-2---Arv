using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb_2___Arv
{
    public class Moped : Vehicle
    {
        public bool HasPedals { get; set; }

        public Moped(string brand = "Yamaha", string model = "Neo's", int year = 2022, string fuelType = "Petrol", int maxSpeed = 45, bool hasPedals = false)
            : base(brand, model, year, fuelType, maxSpeed)
        {
            HasPedals = hasPedals;
        }

        public override void StartEngine()
        {
            Console.WriteLine("Moped engine starts: Brrrrr-brrr-brrr!");
        }

        public void RingHorN()
        {
            Console.WriteLine("Moped horn: Duu-duu!");
        }
    }
}

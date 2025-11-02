using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb_2___Arv
{
    public class SUV : Car
    {
        public bool HasFourWheelDrive { get; set; }

        public SUV(string brand = "Toyota", string model = "RAV4", int year = 2015, string fuelType = "Hybrid", int maxSpeed = 190, int numberOfDoors = 5, bool hasFourWheelDrive = true)
            : base(brand, model, year, fuelType, maxSpeed)
        {
            HasFourWheelDrive = hasFourWheelDrive;
        }

        public void ActivateFourWheelDrive()
        {
            Console.WriteLine("Four-wheel drive activated.");
        }
    }
}

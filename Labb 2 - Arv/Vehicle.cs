using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb_2___Arv
{
    public class Vehicle
    {
        public string Brand { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }
        public string FuelType { get; set; }
        public int MaxSpeed { get; set; }

        public Vehicle(string brand = "Generic", string model = "Standard", int year = 2020, string fuelType = "Diesel", int maxSpeed = 100)
        {
            Brand = brand;
            Model = model;
            Year = year;
            FuelType = fuelType;
            MaxSpeed = maxSpeed;
        }

        public virtual void StartEngine()
        {
            Console.WriteLine("Vehicle engine starts with a rumble...");
        }

        public void StopEngine()
        {
            Console.WriteLine("Vehicle engine stops.");
        }

        public void Honk()
        {
            Console.WriteLine("Vehicle honks: Beep beep!");
        }
    }
}

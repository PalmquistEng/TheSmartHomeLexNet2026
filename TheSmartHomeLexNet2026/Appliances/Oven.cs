using System;
using System.Collections.Generic;
using System.Text;

namespace TheSmartHomeLexNet2026.Appliances
{
    internal class Oven
    {
        private const double EnergyConsumptionKWh = 2.5;
        public string Brand { get; init; }
        public int MaxTemperatureCelsius { get; init; }

        public Oven(string brand, int maxTemperatureCelsius)
        {
            Brand = brand;
            MaxTemperatureCelsius = maxTemperatureCelsius;
        }

        public void StartHeating()
        {
            Console.WriteLine($"Oven {Brand}: Heating started");
        }

        public void StopHeating()
        {
            Console.WriteLine($"Oven {Brand}: Heating is stopped");
        }

        public void PrintHeatingEnergy()
        {
            Console.WriteLine($"Oven {Brand}: Power consumption is {EnergyConsumptionKWh} kWh");
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace TheSmartHomeLexNet2026.Appliances
{
    internal class Oven
    {
        private int _maxTemperatureCelsius;
        private const double PowerConsumptionKWh = 2.5;
        public string Brand { get; init; }
        public int MaxTemperatureCelsius 
        {
            get 
            {
                return _maxTemperatureCelsius;
            }
            private set 
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), "Max temperature value must be greater than 0");
                }
                _maxTemperatureCelsius = value;
            }
        }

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
            Console.WriteLine($"Oven {Brand}: Power consumption is {PowerConsumptionKWh} kWh");
        }
    }
}

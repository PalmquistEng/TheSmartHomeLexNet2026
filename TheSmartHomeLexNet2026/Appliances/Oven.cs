using System;
using System.Collections.Generic;
using System.Text;

namespace TheSmartHomeLexNet2026.Appliances
{
    internal class Oven : Appliance
    {
        private int _maxTemperatureCelsius;
        private const double PowerConsumptionKWh = 2.5;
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

        public Oven(string brand, string room, int maxTemperatureCelsius) : base(brand, room)
        {
            MaxTemperatureCelsius = maxTemperatureCelsius;
        }

        public override void TurnOn()
        {
            base.TurnOn();
            Console.WriteLine($"Oven {Brand}: Heating started");
        }

        public override void TurnOff()
        {
            base.TurnOff();
            Console.WriteLine($"Oven {Brand}: Heating is stopped");
        }

        public void PrintHeatingEnergy()
        {
            Console.WriteLine($"Oven {Brand}: Power consumption is {PowerConsumptionKWh} kWh");
        }
        public override string GetInfo()
        {
            return base.GetInfo();
        }
        public override double GetDailyEnergyUsage()
        {
            return PowerConsumptionKWh;
        }
    }
}

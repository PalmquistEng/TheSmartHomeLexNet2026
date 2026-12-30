using System;
using System.Collections.Generic;
using System.Text;

namespace TheSmartHomeLexNet2026.Appliances
{
    internal class RobotVacuum
    {
        private int _batteryLevelPercentage;
        private const double PowerConsumptionKWh = 0.4;
        public string Brand { get; init; }
        public int BatteryLevelPercentage 
        { 
            get 
            {
                return _batteryLevelPercentage;
            }
            private set
            { 
                if (value < 0 || value > 100)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), "Battery level must have a value between 0 to 100");
                }
                _batteryLevelPercentage = value;
            } 
        }

        public RobotVacuum(string brand, int batteryLevelPercentage)
        {
            Brand = brand;
            BatteryLevelPercentage = batteryLevelPercentage;
        }

        public void StartCleaning()
        {
            Console.WriteLine($"Robot vacuum cleaner {Brand}: Cleaning started");
        }

        public void StopCleaning()
        {
            Console.WriteLine($"Robot vacuum cleaner {Brand}: Cleaning stopped");
        }

        public void PrintCleaningEnergy()
        {
            Console.WriteLine($"Robot vacuum cleaner {Brand}: Power consumtion is {PowerConsumptionKWh} kWh");
        }
    }
}

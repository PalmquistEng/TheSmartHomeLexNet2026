using System;
using System.Collections.Generic;
using System.Text;

namespace TheSmartHomeLexNet2026.Appliances
{
    internal class RobotVacuum
    {
        private const double EnergyConsumptionKWh = 0.4;
        public string Brand { get; init; }
        public int BatteryLevelPercentage { get; protected set; }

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
            Console.WriteLine($"Robot vacuum cleaner {Brand}: Power consumtion is {EnergyConsumptionKWh} kWh");
        }
    }
}

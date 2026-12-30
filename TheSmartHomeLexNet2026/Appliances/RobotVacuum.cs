using System;
using System.Collections.Generic;
using System.Text;

namespace TheSmartHomeLexNet2026.Appliances
{
    internal class RobotVacuum : Appliance
    {
        private int _batteryLevelPercentage;
        private const double PowerConsumptionKWh = 0.4;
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

        public RobotVacuum(string brand, string room, int batteryLevelPercentage) : base(brand, room)
        {
            BatteryLevelPercentage = batteryLevelPercentage;
        }

        public override void TurnOn()
        {
            IsOn = true;
            Console.WriteLine($"Robot vacuum cleaner {Brand}: Cleaning started");
        }

        public override void TurnOff()
        {
            IsOn = false;
            Console.WriteLine($"Robot vacuum cleaner {Brand}: Cleaning stopped");
        }

        public void PrintCleaningEnergy()
        {
            Console.WriteLine($"Robot vacuum cleaner {Brand}: Power consumtion is {PowerConsumptionKWh} kWh");
        }

        public override string GetInfo()
        {
            return $"{base.GetInfo()}, battery level: {BatteryLevelPercentage} %";
        }
        public override double GetDailyEnergyUsage()
        {
            return PowerConsumptionKWh;
        }
    }
}

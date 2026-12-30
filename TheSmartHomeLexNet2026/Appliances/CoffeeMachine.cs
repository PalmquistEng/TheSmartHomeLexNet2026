using System;
using System.Collections.Generic;
using System.Text;

namespace TheSmartHomeLexNet2026.Appliances
{
    internal class CoffeeMachine : Appliance
    {
        private int _cupsPerBrew;
        private const double PowerConsumptionKWh = 0.3;
        public int CupsPerBrew
        {
            get
            {
                return _cupsPerBrew;
            }
            private set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), "Cups per brew value must be greater than 0");
                }
                _cupsPerBrew = value;
            }
        }

        public CoffeeMachine(string brand, string room, int cupsPerBrew) : base(brand, room)
        {
            CupsPerBrew = cupsPerBrew;
        }

        public override void TurnOn()
        {
            base.TurnOn();
            Console.WriteLine($"Coffee machine {Brand}: start brewing");
        }

        public void PrintBrewingEnergy()
        {
            Console.WriteLine($"Coffee machine {Brand}: Power consumption is {PowerConsumptionKWh} kWh");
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

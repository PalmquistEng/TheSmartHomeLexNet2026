using System;
using System.Collections.Generic;
using System.Text;

namespace TheSmartHomeLexNet2026.Appliances
{
    internal class CoffeeMachine
    {
        private int _cupsPerBrew;
        private const double PowerConsumptionKWh = 0.3;
        public string Brand { get; init; }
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

        public CoffeeMachine(string brand, int cupsPerBrew)
        {
            Brand = brand;
            CupsPerBrew = cupsPerBrew;
        }

        public void TurnOn()
        {
            Console.WriteLine($"Coffee machine {Brand}: start brewing");
        }

        public void TurnOff()
        {
            Console.WriteLine($"Coffee machine {Brand}: Stopped brewing");
        }

        public void PrintBrewingEnergy()
        {
            Console.WriteLine($"Coffee machine {Brand}: Power consumption is {PowerConsumptionKWh} kWh");
        }
    }
}

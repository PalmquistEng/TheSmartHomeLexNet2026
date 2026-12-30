namespace TheSmartHomeLexNet2026.Appliances
{
    internal class Refrigerator : Appliance
    {
        private int _temperatureCelsius;
        private const double PowerConsumptionKWh = 3.6;
        public int TemperatureCelsius 
        { 
            get
            {
                return _temperatureCelsius;
            }
            protected set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), "Temperature value must be greater than 0");
                }
                _temperatureCelsius = value;
            }    
        }

        public Refrigerator(string brand, string room, int temperatureCelsius) : base(brand,room)
        {
            TemperatureCelsius = temperatureCelsius;
        }

        public override void TurnOn()
        {
            base.TurnOn();
            Console.WriteLine($"Refrigirator {Brand}: Cooling started");
        }

        public override void TurnOff()
        {
            IsOn = false;
            Console.WriteLine($"Refrigirator {Brand}: Cooling stopped");
        }

        public void PrintCoolingEnergy()
        {
            Console.WriteLine($"Refrigirator {Brand}: Power consumption is {PowerConsumptionKWh} kWh");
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
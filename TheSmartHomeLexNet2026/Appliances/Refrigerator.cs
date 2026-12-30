namespace TheSmartHomeLexNet2026.Appliances
{
    internal class Refrigerator
    {
        private int _temperatureCelsius;
;       private const double PowerConsumptionKWh = 3.6;
        public string Brand { get; init; }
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

        public Refrigerator(string brand, int temperatureCelsius)
        {
            Brand = brand;
            TemperatureCelsius = temperatureCelsius;
        }

        public void StartCooling()
        {
            Console.WriteLine($"Refrigirator {Brand}: Cooling started");
        }

        public void StopCooling()
        {
            Console.WriteLine($"Refrigirator {Brand}: Cooling stopped");
        }

        public void PrintCoolingEnergy()
        {
            Console.WriteLine($"Refrigirator {Brand}: Power consumption is {PowerConsumptionKWh} kWh");
        }

    }
}
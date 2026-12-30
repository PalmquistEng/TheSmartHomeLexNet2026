namespace TheSmartHomeLexNet2026.Appliances
{
    internal class Washer
    {
        private int _capacityKg;
        private const double PowerConsumptionKWh = 1.2;
        public string Brand { get; init; }
        public int CapacityKg 
        {
            get
            {
                return _capacityKg;
            }
            private set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), "Capacity (Kg) value must be greater than 0");
                }
                _capacityKg = value;
            }

        }

        public Washer(string brand, int capacityKg)
        {
            Brand = brand;
            CapacityKg = capacityKg;
        }

        public void StartWash()
        {
            Console.WriteLine($"Washer {Brand}: Washing started");
        }

        public void StopWash()
        {
            Console.WriteLine($"Washer {Brand}: Washing stopped");
        }

        public void PrintWashEnergy()
        {
            Console.WriteLine($"Washer {Brand}: Power consumtion is {PowerConsumptionKWh} kWh");
        }

    }
}
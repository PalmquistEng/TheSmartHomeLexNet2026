namespace TheSmartHomeLexNet2026.Appliances
{
    internal class Washer : Appliance
    {
        private int _capacityKg;
        private const double PowerConsumptionKWh = 1.2;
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

        public Washer(string brand, string room, int capacityKg) : base(brand, room)
        {
            CapacityKg = capacityKg;
        }

        public override void TurnOn()
        {
            base.TurnOn();
            Console.WriteLine($"Washer {Brand}: Washing started");
        }

        public void PrintWashEnergy()
        {
            Console.WriteLine($"Washer {Brand}: Power consumtion is {PowerConsumptionKWh} kWh");
        }

        public override string GetInfo()
        {
            return $"{base.GetInfo()}, capacity: {CapacityKg} kg";
        }
        public override double GetDailyEnergyUsage()
        {
            return PowerConsumptionKWh;
        }
    }
}
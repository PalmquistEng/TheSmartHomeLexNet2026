namespace TheSmartHomeLexNet2026.Appliances
{
    internal class Washer
    {
        private const double EnergyConsumptionKWh = 1.2;
        public string Brand { get; init; }
        public int CapacityKg { get; init; }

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
            Console.WriteLine($"Washer {Brand}: Power consumtion is {EnergyConsumptionKWh} kWh");
        }

    }
}
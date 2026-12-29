namespace TheSmartHomeLexNet2026.Appliances
{
    internal class Refrigerator
    {
        private const double EnergyConsumptionKWh = 3.6;
        public string Brand { get; init; }
        public int TemperatureCelsius { get; protected set; }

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
            Console.WriteLine($"Refrigirator {Brand}: Power consumption is {EnergyConsumptionKWh} kWh");
        }

    }
}
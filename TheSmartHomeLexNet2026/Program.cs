using TheSmartHomeLexNet2026.Appliances;

namespace TheSmartHomeLexNet2026
{
    internal class Program
    {
        static void Main()
        {
            List<object> devices = new List<object>();
            // TODO: Skapa en av varje apparat och lägg dem i devices.
            devices.Add(new Washer("LG", 9));
            devices.Add(new Refrigerator("Samsung", 4));
            devices.Add(new Oven("Electrolux", 250));
            devices.Add(new RobotVacuum("Xiaomi", 80));
            devices.Add(new CoffeeMachine("Moccamaster", 6));

            Appliance appliance = new Appliance("LG", "hall")
            {
                IsOn = true
            };


            RunMorningRoutine(devices);
            Console.WriteLine();
            ReportAllEnergy(devices);

        }
        static void RunMorningRoutine(List<object> devices)
        {
            foreach (object device in devices)
            {
                // TODO: Kontrollera typen med is.
                // Casta till rätt typ och anropa start- och stoppmetoden.
                if (device is Washer)
                {
                    Washer washer = (Washer)device; // explicit casting
                    washer.TurnOn();
                    washer.TurnOff();
                }
                if (device is Refrigerator)
                {
                    Refrigerator refrigerator = (Refrigerator)device;
                    refrigerator.TurnOn();
                    refrigerator.TurnOff();
                }
                if (device is Oven)
                {
                    Oven oven = (Oven)device;
                    oven.TurnOn();
                    oven.TurnOff();
                }
                if (device is RobotVacuum)
                {
                    RobotVacuum robotVacuum = (RobotVacuum)device;
                    robotVacuum.TurnOn();
                    robotVacuum.TurnOff();
                }
                if (device is CoffeeMachine)
                {
                    CoffeeMachine coffeeMachine = (CoffeeMachine)device;
                    coffeeMachine.TurnOn();
                    coffeeMachine.TurnOff();
                }
            }
        }
        static void ReportAllEnergy(List<object> devices)
        {
            foreach (object device in devices)
            {
                // TODO: Kontrollera typen och casta.
                if (device is Washer washer) // pattern matching
                {
                    washer.PrintWashEnergy();
                }
                if (device is Refrigerator refrigerator)
                {
                    refrigerator.PrintCoolingEnergy();
                }
                if (device is Oven oven)
                {
                    oven.PrintHeatingEnergy();
                }
                if (device is RobotVacuum robotVacuum)
                {
                    robotVacuum.PrintCleaningEnergy();
                }
                if (device is CoffeeMachine coffeeMachine)
                {
                    coffeeMachine.PrintBrewingEnergy();
                }
            }
        }
    }
}

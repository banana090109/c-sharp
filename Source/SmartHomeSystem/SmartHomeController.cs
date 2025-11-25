namespace SmartHomeSystem
{
    public class SmartHomeController
    {
        public List<ISwitchable> switchableDevices = new List<ISwitchable>();
        public List<IEnergyConsumer> energyDevices  = new List<IEnergyConsumer>();
        public void AddDevice(ISwitchable device)
        {
            switchableDevices.Add(device);
        }
        public void AddEnergyDevice(IEnergyConsumer device)
        {
            energyDevices.Add(device);
        }
        public void TurnAllOn()
        {
            foreach (var device in switchableDevices)
            {
                device.TurnOn(); 
            }
        }
        public void TurnAllOff()
        {
            foreach (var device in switchableDevices)
            {
                device.TurnOff();
            }
        }
        public void ShowEnergyReport(int hours)
        {
            Console.WriteLine($"Звіт про споживання енергії за {hours} год:");
            double summ = 0;
            foreach (var device in energyDevices)
            {
                double EnergyUsed = device.GetEnergyUsage(hours);
                summ += EnergyUsed;
                Console.WriteLine($"{device.DeviceName}: {EnergyUsed:F2} кВт·год (потужність: {device.PowerConsumption} Вт)");
            }
            Console.WriteLine($"Загальне споживання: {summ:F2} кВт·год " +
                $"Вартість (~4 грн/кВт·год): {summ * 4:F2} грн");
        }
    }
}

namespace SmartHomeSystem
{
    public class Program
    {
        static void Main(string[] args)
        {
            SmartHomeController smartHomeController = new SmartHomeController();
            Light device1 = new Light() { Name = "Лампа у вітальні" };
            //device1.Name = "Лампа у вітальні";
            AirConditioner device2 = new AirConditioner() { Name = "Кондиціонер у спальні" };
            CoffeeMachine device3 = new CoffeeMachine() { Name = "Кавомашина на кухні" };
            MotionSensor device4 = new MotionSensor() { Name = "Датчик руху у коридорі" };

            smartHomeController.AddDevice(device1);
            smartHomeController.AddDevice(device2);
            smartHomeController.AddDevice(device3);
            smartHomeController.AddDevice(device4);

            smartHomeController.AddEnergyDevice(device1);
            smartHomeController.AddEnergyDevice(device2);
            smartHomeController.AddEnergyDevice(device3);

            smartHomeController.TurnAllOn();
            device1.PrintStatus();
            device2.PrintStatus();
            device3.PrintStatus();
            device4.PrintStatus();

            smartHomeController.ShowEnergyReport(5);

            smartHomeController.TurnAllOff();
        }
    }
}
